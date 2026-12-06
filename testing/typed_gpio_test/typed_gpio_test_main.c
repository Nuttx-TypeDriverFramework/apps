/* NSH built-in board verification utility for OS_FAMILY_GPIO:
 *   - info                : inspect static info, runtime state, and logic level
 *   - led [cycles]        : chase LED0..2 and verify toggle + readback
 *   - key [timeout_ms]    : wait for SW2 (key0) EXTI2 activate edge + debounce
 *   - loopback            : verify PE6(H1.5) <-> PE11(H1.6) I/O, listener, wait_edge
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack buffers.
 */
#include <nuttx/config.h>
#include <nuttx/semaphore.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/gpio.h>
#include <nuttx/typed/types.h>

#include <inttypes.h>
#include <pthread.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

typedef struct gpio_named_alias
{
  const char          *label;
  const os_gpio_alias *alias;
} gpio_named_alias;

static const gpio_named_alias k_board_gpios[] =
{
#ifdef OS_ALIAS_LED0
  { "led0",      OS_ALIAS_LED0 },
#endif
#ifdef OS_ALIAS_LED1
  { "led1",      OS_ALIAS_LED1 },
#endif
#ifdef OS_ALIAS_LED2
  { "led2",      OS_ALIAS_LED2 },
#endif
#ifdef OS_ALIAS_KEY0
  { "key0",      OS_ALIAS_KEY0 },
#endif
#ifdef OS_ALIAS_WKUP
  { "wkup",      OS_ALIAS_WKUP },
#endif
#ifdef OS_ALIAS_PHY_RST
  { "phy_rst",   OS_ALIAS_PHY_RST },
#endif
#ifdef OS_ALIAS_GPIO_OUT0
  { "gpio_out0", OS_ALIAS_GPIO_OUT0 },
#endif
#ifdef OS_ALIAS_GPIO_IN0
  { "gpio_in0",  OS_ALIAS_GPIO_IN0 },
#endif
};

static const char *dir_label(os_gpio_direction dir)
{
  return dir == OS_GPIO_DIR_OUTPUT ? "OUT" : "IN";
}

static const char *drive_label(os_gpio_drive drive)
{
  return drive == OS_GPIO_DRIVE_OPEN_DRAIN ? "OD" : "PP";
}

static const char *pull_label(os_gpio_pull pull)
{
  switch (pull)
    {
      case OS_GPIO_PULL_UP:   return "UP";
      case OS_GPIO_PULL_DOWN: return "DOWN";
      default:                return "NONE";
    }
}

static const char *level_label(os_gpio_level level)
{
  return level == OS_GPIO_ACTIVE ? "ACTIVE" : "INACTIVE";
}

static const char *edge_label(os_gpio_edge edge)
{
  switch (edge)
    {
      case OS_GPIO_EDGE_ACTIVATE:   return "ACTIVATE";
      case OS_GPIO_EDGE_DEACTIVATE: return "DEACTIVATE";
      case OS_GPIO_EDGE_BOTH:       return "BOTH";
      default:                      return "NONE";
    }
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  typed_gpio_test info\n");
  printf("  typed_gpio_test led [cycles]\n");
  printf("  typed_gpio_test key [timeout_ms]\n");
  printf("  typed_gpio_test loopback\n");
}

static int cmd_info(void)
{
  size_t count = sizeof(k_board_gpios) / sizeof(k_board_gpios[0]);
  size_t i;
  int found = 0;

  printf("%-10s %-4s %-3s %-5s %-4s %-6s %-6s %-7s %-8s\n",
         "ALIAS", "DIR", "DRV", "PULL", "ALOW", "CAPS", "DEBms", "EDGES", "LEVEL");

  for (i = 0u; i < count; i++)
    {
      os_gpio h = OS_GPIO_INVALID;
      os_gpio_info info;
      os_gpio_state st;
      os_gpio_level lvl = OS_GPIO_INACTIVE;
      os_result res;

      res = os_gpio_open(k_board_gpios[i].alias, &h);
      if (res.code == OS_NOT_FOUND)
        {
          printf("%-10s <not present on this DTB>\n", k_board_gpios[i].label);
          continue;
        }

      if (res.code != OS_OK)
        {
          printf("%-10s [FAIL] open err=%u\n",
                 k_board_gpios[i].label, (unsigned)res.code);
          continue;
        }

      found++;
      memset(&info, 0, sizeof(info));
      memset(&st, 0, sizeof(st));

      res = os_gpio_get_info(h, &info);
      if (res.code == OS_OK)
        {
          res = os_gpio_get_state(h, &st);
        }
      if (res.code == OS_OK)
        {
          res = os_gpio_read(h, &lvl);
        }

      if (res.code == OS_OK)
        {
          printf("%-10s %-4s %-3s %-5s %-4s 0x%02" PRIx32 "   %-6" PRIu32 " %-7" PRIu32 " %-8s\n",
                 k_board_gpios[i].label,
                 dir_label(info.direction),
                 drive_label(info.drive),
                 pull_label(info.pull),
                 info.active_low ? "yes" : "no",
                 info.caps,
                 info.debounce_ms,
                 st.edge_count,
                 level_label(lvl));
        }
      else
        {
          printf("%-10s [FAIL] query err=%u\n",
                 k_board_gpios[i].label, (unsigned)res.code);
        }

      (void)os_gpio_close(h, OS_DEADLINE_MS(500));
    }

  printf("[INFO] %d GPIO alias(es) active.\n", found);
  return 0;
}

static int cmd_led(uint32_t cycles)
{
#if defined(OS_ALIAS_LED0) && defined(OS_ALIAS_LED1) && defined(OS_ALIAS_LED2)
  const os_gpio_alias *aliases[3] =
  {
    OS_ALIAS_LED0,
    OS_ALIAS_LED1,
    OS_ALIAS_LED2
  };
  os_gpio leds[3] =
  {
    OS_GPIO_INVALID,
    OS_GPIO_INVALID,
    OS_GPIO_INVALID
  };
  uint32_t c;
  uint32_t i;
  int rc = 0;

  for (i = 0u; i < 3u; i++)
    {
      os_result res = os_gpio_open(aliases[i], &leds[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] open led%" PRIu32 " failed (code=%u)\n",
                 i, (unsigned)res.code);
          rc = 1;
          goto cleanup;
        }
    }

  printf("[LED] running %" PRIu32 " chase cycle(s) on led0..led2...\n", cycles);
  for (c = 0u; c < cycles; c++)
    {
      for (i = 0u; i < 3u; i++)
        {
          os_gpio_level lvl = OS_GPIO_INACTIVE;

          if (os_gpio_write(leds[i], OS_GPIO_ACTIVE).code != OS_OK ||
              os_gpio_read(leds[i], &lvl).code != OS_OK ||
              lvl != OS_GPIO_ACTIVE)
            {
              printf("[FAIL] led%" PRIu32 " write/read ACTIVE mismatch\n", i);
              rc = 1;
              goto cleanup;
            }

          usleep(120000);

          if (os_gpio_write(leds[i], OS_GPIO_INACTIVE).code != OS_OK ||
              os_gpio_read(leds[i], &lvl).code != OS_OK ||
              lvl != OS_GPIO_INACTIVE)
            {
              printf("[FAIL] led%" PRIu32 " write/read INACTIVE mismatch\n", i);
              rc = 1;
              goto cleanup;
            }
        }
    }

  for (i = 0u; i < 3u; i++)
    {
      os_gpio_level lvl = OS_GPIO_INACTIVE;

      if (os_gpio_toggle(leds[i]).code != OS_OK ||
          os_gpio_read(leds[i], &lvl).code != OS_OK ||
          lvl != OS_GPIO_ACTIVE)
        {
          printf("[FAIL] led%" PRIu32 " first toggle did not reach ACTIVE\n", i);
          rc = 1;
          goto cleanup;
        }

      usleep(80000);

      if (os_gpio_toggle(leds[i]).code != OS_OK ||
          os_gpio_read(leds[i], &lvl).code != OS_OK ||
          lvl != OS_GPIO_INACTIVE)
        {
          printf("[FAIL] led%" PRIu32 " second toggle did not return to INACTIVE\n", i);
          rc = 1;
          goto cleanup;
        }
    }

  printf("[PASS] led chase & toggle readback verified.\n");

cleanup:
  for (i = 0u; i < 3u; i++)
    {
      if (leds[i].v != 0u)
        {
          (void)os_gpio_write(leds[i], OS_GPIO_INACTIVE);
          (void)os_gpio_close(leds[i], OS_DEADLINE_MS(500));
        }
    }

  return rc;
#else
  (void)cycles;
  printf("[SKIP] LED aliases not compiled into firmware.\n");
  return 1;
#endif
}

static int cmd_key(uint32_t timeout_ms)
{
#ifdef OS_ALIAS_KEY0
  os_gpio key = OS_GPIO_INVALID;
  os_gpio_info info;
  os_gpio_state before;
  os_gpio_state after;
  os_gpio_event ev;
  os_result res;
  int rc = 0;

  res = os_gpio_open(OS_ALIAS_KEY0, &key);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open key0 failed (code=%u)\n", (unsigned)res.code);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&before, 0, sizeof(before));
  memset(&after, 0, sizeof(after));
  memset(&ev, 0, sizeof(ev));

  (void)os_gpio_get_info(key, &info);
  (void)os_gpio_get_state(key, &before);

  printf("[KEY] key0 ready (active_low=%s, pull=%s, debounce=%" PRIu32 " ms, edges=%" PRIu32 ").\n",
         info.active_low ? "yes" : "no",
         pull_label(info.pull),
         info.debounce_ms,
         before.edge_count);
  printf("[KEY] press SW2 within %" PRIu32 " ms...\n", timeout_ms);

  res = os_gpio_wait_edge(key, OS_GPIO_EDGE_ACTIVATE, &ev,
                          OS_DEADLINE_MS(timeout_ms));
  if (res.code == OS_OK)
    {
      (void)os_gpio_get_state(key, &after);
      printf("[PASS] SW2 edge received: edge=%s level=%s seq=%" PRIu32
             " ts=%" PRIu64 " ns edges=%" PRIu32 "->%" PRIu32 "\n",
             edge_label(ev.edge),
             level_label(ev.level),
             ev.seq,
             ev.timestamp_ns,
             before.edge_count,
             after.edge_count);
    }
  else if (res.code == OS_TIMEOUT)
    {
      printf("[TIMEOUT] no SW2 press within %" PRIu32 " ms.\n", timeout_ms);
      rc = 1;
    }
  else
    {
      printf("[FAIL] os_gpio_wait_edge failed (code=%u)\n", (unsigned)res.code);
      rc = 1;
    }

  (void)os_gpio_close(key, OS_DEADLINE_MS(500));
  return rc;
#else
  (void)timeout_ms;
  printf("[SKIP] key0 alias not compiled into firmware.\n");
  return 1;
#endif
}

#if defined(OS_ALIAS_GPIO_OUT0) && defined(OS_ALIAS_GPIO_IN0)
typedef struct loopback_listener_ctx
{
  os_gpio_listener base;
  sem_t            sem;
  volatile uint32_t activate_count;
  volatile uint32_t deactivate_count;
  volatile uint32_t total_count;
} loopback_listener_ctx;

static void loopback_on_edge(os_gpio_listener *self, const os_gpio_event *ev)
{
  loopback_listener_ctx *ctx;

  if (self == NULL || ev == NULL)
    {
      return;
    }

  ctx = OS_CONTAINER_OF(self, loopback_listener_ctx, base);
  if (ev->edge == OS_GPIO_EDGE_ACTIVATE)
    {
      ctx->activate_count++;
    }
  else if (ev->edge == OS_GPIO_EDGE_DEACTIVATE)
    {
      ctx->deactivate_count++;
    }

  ctx->total_count++;
  (void)nxsem_post(&ctx->sem);
}

typedef struct loopback_pulse_ctx
{
  os_gpio       out_gpio;
  sem_t         ready_sem;
  os_gpio_level target_level;
  os_result     write_res;
} loopback_pulse_ctx;

static pthread_addr_t loopback_pulse_entry(pthread_addr_t arg)
{
  loopback_pulse_ctx *ctx = (loopback_pulse_ctx *)(uintptr_t)arg;

  (void)nxsem_post(&ctx->ready_sem);
  usleep(20000);
  ctx->write_res = os_gpio_write(ctx->out_gpio, ctx->target_level);
  return (pthread_addr_t)0;
}

static int verify_wait_edge_step(os_gpio out_gpio,
                                 os_gpio in_gpio,
                                 os_gpio_level target_level,
                                 uint32_t expected_edge)
{
  loopback_pulse_ctx pctx;
  os_gpio_event ev;
  pthread_t th;
  os_result res;
  int rc;

  memset(&pctx, 0, sizeof(pctx));
  memset(&ev, 0, sizeof(ev));
  pctx.out_gpio = out_gpio;
  pctx.target_level = target_level;
  (void)nxsem_init(&pctx.ready_sem, 0, 0);

  rc = pthread_create(&th, NULL, loopback_pulse_entry,
                      (pthread_addr_t)(uintptr_t)&pctx);
  if (rc != 0)
    {
      (void)nxsem_destroy(&pctx.ready_sem);
      printf("[FAIL] pthread_create failed: %d\n", rc);
      return 1;
    }

  (void)nxsem_wait(&pctx.ready_sem);
  res = os_gpio_wait_edge(in_gpio, expected_edge, &ev, OS_DEADLINE_MS(1000));
  (void)pthread_join(th, NULL);
  (void)nxsem_destroy(&pctx.ready_sem);

  if (pctx.write_res.code != OS_OK)
    {
      printf("[FAIL] helper write failed (code=%u)\n",
             (unsigned)pctx.write_res.code);
      return 1;
    }

  if (res.code != OS_OK ||
      (uint32_t)ev.edge != expected_edge ||
      ev.level != target_level)
    {
      printf("[FAIL] wait_edge(%s) failed: code=%u edge=%s level=%s\n",
             edge_label((os_gpio_edge)expected_edge),
             (unsigned)res.code,
             edge_label(ev.edge),
             level_label(ev.level));
      return 1;
    }

  return 0;
}
#endif

static int cmd_loopback(void)
{
#if defined(OS_ALIAS_GPIO_OUT0) && defined(OS_ALIAS_GPIO_IN0)
  os_gpio out0 = OS_GPIO_INVALID;
  os_gpio in0 = OS_GPIO_INVALID;
  loopback_listener_ctx lctx;
  os_gpio_state st_before;
  os_gpio_state st_after;
  os_gpio_level lvl = OS_GPIO_INACTIVE;
  os_result res;
  uint32_t i;
  int rc = 0;

  res = os_gpio_open(OS_ALIAS_GPIO_OUT0, &out0);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open gpio_out0 failed (code=%u)\n", (unsigned)res.code);
      return 1;
    }

  res = os_gpio_open(OS_ALIAS_GPIO_IN0, &in0);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open gpio_in0 failed (code=%u)\n", (unsigned)res.code);
      (void)os_gpio_close(out0, OS_DEADLINE_MS(500));
      return 1;
    }

  /* 1. Static level drive & readback check */
  if (os_gpio_write(out0, OS_GPIO_INACTIVE).code != OS_OK)
    {
      printf("[FAIL] write gpio_out0 INACTIVE failed\n");
      rc = 1;
      goto cleanup;
    }
  usleep(2000);
  if (os_gpio_read(in0, &lvl).code != OS_OK || lvl != OS_GPIO_INACTIVE)
    {
      printf("[FAIL] loopback LOW mismatch (got %s). Connect jumper PE6(H1.5) <-> PE11(H1.6).\n",
             level_label(lvl));
      rc = 1;
      goto cleanup;
    }

  if (os_gpio_write(out0, OS_GPIO_ACTIVE).code != OS_OK)
    {
      printf("[FAIL] write gpio_out0 ACTIVE failed\n");
      rc = 1;
      goto cleanup;
    }
  usleep(2000);
  if (os_gpio_read(in0, &lvl).code != OS_OK || lvl != OS_GPIO_ACTIVE)
    {
      printf("[FAIL] loopback HIGH mismatch (got %s). Connect jumper PE6(H1.5) <-> PE11(H1.6).\n",
             level_label(lvl));
      rc = 1;
      goto cleanup;
    }

  (void)os_gpio_write(out0, OS_GPIO_INACTIVE);
  usleep(2000);
  printf("[LOOPBACK] 1/3 level drive & readback PASS.\n");

  /* 2. Dual-edge EXTI11 intrusive listener check */
  memset(&lctx, 0, sizeof(lctx));
  lctx.base.on_edge = loopback_on_edge;
  (void)nxsem_init(&lctx.sem, 0, 0);
  memset(&st_before, 0, sizeof(st_before));
  memset(&st_after, 0, sizeof(st_after));
  (void)os_gpio_get_state(in0, &st_before);

  res = os_gpio_set_listener(in0, &lctx.base, OS_GPIO_EDGE_BOTH);
  if (res.code != OS_OK)
    {
      (void)nxsem_destroy(&lctx.sem);
      printf("[FAIL] os_gpio_set_listener failed (code=%u)\n",
             (unsigned)res.code);
      rc = 1;
      goto cleanup;
    }

  for (i = 0u; i < 10u; i++)
    {
      if (os_gpio_toggle(out0).code != OS_OK)
        {
          printf("[FAIL] toggle gpio_out0 failed at iter %" PRIu32 "\n", i);
          rc = 1;
          break;
        }
      usleep(2000);
    }

  usleep(5000);
  (void)os_gpio_set_listener(in0, NULL, OS_GPIO_EDGE_NONE);
  (void)os_gpio_get_state(in0, &st_after);
  (void)nxsem_destroy(&lctx.sem);

  if (rc != 0)
    {
      goto cleanup;
    }

  if (lctx.activate_count != 5u ||
      lctx.deactivate_count != 5u ||
      lctx.total_count != 10u ||
      (st_after.edge_count - st_before.edge_count) != 10u)
    {
      printf("[FAIL] listener edge count mismatch: act=%" PRIu32 " deact=%" PRIu32
             " total=%" PRIu32 " state_delta=%" PRIu32 "\n",
             lctx.activate_count,
             lctx.deactivate_count,
             lctx.total_count,
             st_after.edge_count - st_before.edge_count);
      rc = 1;
      goto cleanup;
    }

  printf("[LOOPBACK] 2/3 EXTI11 dual-edge listener (5 ACTIVATE + 5 DEACTIVATE) PASS.\n");

  /* 3. Synchronous blocking os_gpio_wait_edge check */
  (void)os_gpio_write(out0, OS_GPIO_INACTIVE);
  usleep(2000);

  if (verify_wait_edge_step(out0, in0, OS_GPIO_ACTIVE,
                            OS_GPIO_EDGE_ACTIVATE) != 0 ||
      verify_wait_edge_step(out0, in0, OS_GPIO_INACTIVE,
                            OS_GPIO_EDGE_DEACTIVATE) != 0)
    {
      rc = 1;
      goto cleanup;
    }

  printf("[LOOPBACK] 3/3 os_gpio_wait_edge (ACTIVATE + DEACTIVATE) PASS.\n");
  printf("[PASS] GPIO loopback regression completed.\n");

cleanup:
  if (out0.v != 0u)
    {
      (void)os_gpio_write(out0, OS_GPIO_INACTIVE);
      (void)os_gpio_close(out0, OS_DEADLINE_MS(500));
    }
  if (in0.v != 0u)
    {
      (void)os_gpio_close(in0, OS_DEADLINE_MS(500));
    }

  return rc;
#else
  printf("[SKIP] gpio_out0/gpio_in0 aliases not compiled into firmware.\n");
  return 1;
#endif
}

int main(int argc, char *argv[])
{
  if (argc < 2)
    {
      print_usage();
      return 1;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info();
    }

  if (strcmp(argv[1], "led") == 0)
    {
      uint32_t cycles = 3u;
      if (argc >= 3)
        {
          unsigned long parsed = strtoul(argv[2], NULL, 0);
          if (parsed == 0ul || parsed > 100ul)
            {
              printf("[FAIL] invalid cycles '%s' (expected 1..100)\n", argv[2]);
              return 1;
            }
          cycles = (uint32_t)parsed;
        }
      return cmd_led(cycles);
    }

  if (strcmp(argv[1], "key") == 0)
    {
      uint32_t timeout_ms = 10000u;
      if (argc >= 3)
        {
          unsigned long parsed = strtoul(argv[2], NULL, 0);
          if (parsed == 0ul || parsed > 600000ul)
            {
              printf("[FAIL] invalid timeout_ms '%s'\n", argv[2]);
              return 1;
            }
          timeout_ms = (uint32_t)parsed;
        }
      return cmd_key(timeout_ms);
    }

  if (strcmp(argv[1], "loopback") == 0)
    {
      return cmd_loopback();
    }

  print_usage();
  return 1;
}
