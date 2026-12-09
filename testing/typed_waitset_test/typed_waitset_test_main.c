/* NSH built-in verification utility for os_waitset (waitset_test):
 *   - basic   : software signals, FIFO coalescing, wake priority, abort/reset,
 *               immediate timeout, and fail-closed destroy while bound
 *   - oneshot : OS_WAITSET_FLAG_ONESHOT auto-disarm, disarmed edge
 *               accumulation, and zero-loss os_waitset_rearm()
 *   - multi   : multi-threaded producer + 2 concurrent max_events=1 consumers
 *               (baton-pass relay) and cross-thread os_waitset_abort()
 *   - hw      : real-silicon single-thread Reactor multiplexing TIM5 timer0,
 *               optional GPIO EXTI buttons (key0/wkup), optional RTC alarm
 *               watcher (rtc0), and a cross-thread software stop signal
 *   - all     : run all 4 suites and print summary
 *
 * Strictly pure typed public APIs: zero vendor HAL headers, zero libm, zero
 * floating-point formatting, zero parent-relative includes, zero large stack
 * temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#include <nuttx/typed/waitset.h>
#include <nuttx/typed/waitset_adapters.h>

#include <inttypes.h>
#include <pthread.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <string.h>

#ifdef CONFIG_TYPED_DRIVER_FRAMEWORK

#define WAITSET_TEST_CLOSE_MS        500u
#define WAITSET_TEST_TIMER_PERIOD_NS UINT64_C(20000000) /* 20 ms */
#define WAITSET_TEST_HW_STOP_US      UINT32_C(120000)   /* 120 ms (~6 ticks) */
#define WAITSET_TEST_MIN_TIMER_EV    4u
#define WAITSET_TEST_HW_STOP_BIT     (UINT32_C(1) << 0)

enum waitset_test_keys
{
  WS_KEY_SIG1  = 101u,
  WS_KEY_SIG2  = 102u,
  WS_KEY_SIG3  = 103u,
  WS_KEY_ONE   = 201u,
  WS_KEY_NORM  = 202u,
  WS_KEY_M1    = 301u,
  WS_KEY_M2    = 302u,
  WS_KEY_TIMER = 401u,
  WS_KEY_KEY0  = 402u,
  WS_KEY_WKUP  = 403u,
  WS_KEY_RTC   = 404u,
  WS_KEY_STOP  = 405u
};

static void waitset_test_usage(void)
{
  printf("Usage:\n");
  printf("  waitset_test basic\n");
  printf("  waitset_test oneshot\n");
  printf("  waitset_test multi\n");
  printf("  waitset_test hw\n");
  printf("  waitset_test all\n");
}

static int wait_for_active_waiters(os_waitset *ws,
                                   uint32_t expected,
                                   uint32_t timeout_ms)
{
  os_deadline dl = OS_DEADLINE_MS(timeout_ms);
  os_waitset_state st;
  os_result res;

  for (; ; )
    {
      memset(&st, 0, sizeof(st));
      res = os_waitset_get_state(ws, &st);
      if (res.code != OS_OK)
        {
          return -1;
        }

      if (st.active_waiters >= expected)
        {
          return 0;
        }

      if (os_typed_deadline_expired(dl))
        {
          return -1;
        }

      os_typed_sleep_us(2000u);
    }
}

/* =========================================================================
 * Suite 1: basic
 * ========================================================================= */
static int cmd_basic(void)
{
  os_waitset ws;
  os_waitset_entry e1;
  os_waitset_entry e2;
  os_waitset_entry e3;
  os_waitset_event evs[4];
  os_waitset_state st;
  os_result res;
  uint32_t ev_cnt = 0u;
  bool ws_init = false;
  bool e1_bound = false;
  bool e2_bound = false;
  bool e3_bound = false;
  int rc = 1;

  memset(&ws, 0, sizeof(ws));
  memset(&e1, 0, sizeof(e1));
  memset(&e2, 0, sizeof(e2));
  memset(&e3, 0, sizeof(e3));
  memset(evs, 0, sizeof(evs));
  memset(&st, 0, sizeof(st));

  res = os_waitset_init(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: os_waitset_init failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  ws_init = true;

  res = os_waitset_get_state(&ws, &st);
  if (res.code != OS_OK || st.bound_count != 0u || st.ready_count != 0u ||
      st.active_waiters != 0u || st.wake_pending || st.aborted)
    {
      printf("[FAIL] basic: unexpected initial state (code=%u bound=%" PRIu32
             " ready=%" PRIu32 " waiters=%" PRIu32 ")\n",
             (unsigned)res.code, st.bound_count, st.ready_count,
             st.active_waiters);
      goto out;
    }

  /* 1. OS_DEADLINE_IMMEDIATE timeout must return OS_TIMEOUT & *out_count==0 */
  ev_cnt = 99u;
  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_TIMEOUT || ev_cnt != 0u)
    {
      printf("[FAIL] basic: immediate wait expected OS_TIMEOUT/0, got code=%u cnt=%" PRIu32 "\n",
             (unsigned)res.code, ev_cnt);
      goto out;
    }

  /* 2. Attach 3 software signals + reject duplicate attach */
  res = os_waitset_attach_signal(&ws, &e1, WS_KEY_SIG1, OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: attach e1 failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  e1_bound = true;

  res = os_waitset_attach_signal(&ws, &e1, WS_KEY_SIG1, OS_WAITSET_FLAG_NONE);
  if (res.code != OS_ALREADY_EXISTS)
    {
      printf("[FAIL] basic: duplicate attach expected OS_ALREADY_EXISTS, got %u\n",
             (unsigned)res.code);
      goto out;
    }

  res = os_waitset_attach_signal(&ws, &e2, WS_KEY_SIG2, OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: attach e2 failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  e2_bound = true;

  res = os_waitset_attach_signal(&ws, &e3, WS_KEY_SIG3, OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: attach e3 failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  e3_bound = true;

  /* 3. destroy() must fail closed with OS_BUSY while entries are bound */
  res = os_waitset_destroy(&ws);
  if (res.code != OS_BUSY)
    {
      printf("[FAIL] basic: destroy while bound expected OS_BUSY, got %u\n",
             (unsigned)res.code);
      goto out;
    }

  /* 4. FIFO ordering + bit coalescing on e1 before wait() */
  if (os_waitset_user_signal(&e1, UINT32_C(0x01)).code != OS_OK ||
      os_waitset_user_signal(&e2, UINT32_C(0x10)).code != OS_OK ||
      os_waitset_user_signal(&e3, UINT32_C(0x100)).code != OS_OK ||
      os_waitset_user_signal(&e1, UINT32_C(0x04)).code != OS_OK)
    {
      printf("[FAIL] basic: user_signal sequence failed\n");
      goto out;
    }

  res = os_waitset_get_state(&ws, &st);
  if (res.code != OS_OK || st.bound_count != 3u || st.ready_count != 3u)
    {
      printf("[FAIL] basic: expected bound=3 ready=3, got bound=%" PRIu32
             " ready=%" PRIu32 "\n", st.bound_count, st.ready_count);
      goto out;
    }

  /* Batch harvest max_events = 2 -> [e1(0x05), e2(0x10)] */
  res = os_waitset_wait(&ws, evs, 2u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 2u ||
      evs[0].source_kind != (uint32_t)OS_WAITSET_SOURCE_SIGNAL ||
      evs[0].user_key != WS_KEY_SIG1 ||
      evs[0].events != UINT32_C(0x05) ||
      evs[0].entry != &e1 ||
      evs[1].source_kind != (uint32_t)OS_WAITSET_SOURCE_SIGNAL ||
      evs[1].user_key != WS_KEY_SIG2 ||
      evs[1].events != UINT32_C(0x10) ||
      evs[1].entry != &e2)
    {
      printf("[FAIL] basic: FIFO/coalesce batch 1 mismatch (code=%u cnt=%" PRIu32
             " k0=%" PRIu64 " ev0=0x%" PRIx32 " k1=%" PRIu64 " ev1=0x%" PRIx32 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].user_key, evs[0].events,
             evs[1].user_key, evs[1].events);
      goto out;
    }

  /* Second batch -> [e3(0x100)] */
  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].source_kind != (uint32_t)OS_WAITSET_SOURCE_SIGNAL ||
      evs[0].user_key != WS_KEY_SIG3 ||
      evs[0].events != UINT32_C(0x100) ||
      evs[0].entry != &e3)
    {
      printf("[FAIL] basic: FIFO batch 2 mismatch (code=%u cnt=%" PRIu32
             " k0=%" PRIu64 " ev0=0x%" PRIx32 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].user_key, evs[0].events);
      goto out;
    }

  /* 5. os_waitset_wake() non-starvation priority over ready entries */
  if (os_waitset_user_signal(&e1, UINT32_C(0x20)).code != OS_OK ||
      os_waitset_user_signal(&e2, UINT32_C(0x40)).code != OS_OK ||
      os_waitset_wake(&ws).code != OS_OK)
    {
      printf("[FAIL] basic: signal/wake setup failed\n");
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 1u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].source_kind != (uint32_t)OS_WAITSET_SOURCE_WAKE ||
      evs[0].events != (uint32_t)OS_WAITSET_EV_WAKE ||
      evs[0].user_key != 0u ||
      evs[0].entry != NULL)
    {
      printf("[FAIL] basic: wake priority check failed (code=%u kind=%" PRIu32
             " ev=0x%" PRIx32 " key=%" PRIu64 ")\n",
             (unsigned)res.code, evs[0].source_kind, evs[0].events,
             evs[0].user_key);
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 2u ||
      evs[0].user_key != WS_KEY_SIG1 || evs[0].events != UINT32_C(0x20) ||
      evs[1].user_key != WS_KEY_SIG2 || evs[1].events != UINT32_C(0x40))
    {
      printf("[FAIL] basic: post-wake drain mismatch (code=%u cnt=%" PRIu32 ")\n",
             (unsigned)res.code, ev_cnt);
      goto out;
    }

  /* 6. os_waitset_abort() + os_waitset_reset_abort() preserving ready queue */
  if (os_waitset_user_signal(&e3, UINT32_C(0x80)).code != OS_OK ||
      os_waitset_abort(&ws).code != OS_OK)
    {
      printf("[FAIL] basic: abort setup failed\n");
      goto out;
    }

  ev_cnt = 77u;
  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_MS(50));
  if (res.code != OS_CANCELLED || ev_cnt != 0u)
    {
      printf("[FAIL] basic: aborted wait expected OS_CANCELLED/0, got code=%u cnt=%" PRIu32 "\n",
             (unsigned)res.code, ev_cnt);
      goto out;
    }

  res = os_waitset_reset_abort(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: reset_abort failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].user_key != WS_KEY_SIG3 || evs[0].events != UINT32_C(0x80))
    {
      printf("[FAIL] basic: post-reset_abort event lost (code=%u cnt=%" PRIu32
             " key=%" PRIu64 " ev=0x%" PRIx32 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].user_key, evs[0].events);
      goto out;
    }

  /* 7. Clean detach, duplicate detach rejection, and destroy */
  if (os_waitset_detach(&e1).code != OS_OK)
    {
      printf("[FAIL] basic: detach e1 failed\n");
      goto out;
    }

  e1_bound = false;

  if (os_waitset_detach(&e1).code != OS_NOT_FOUND)
    {
      printf("[FAIL] basic: duplicate detach e1 expected OS_NOT_FOUND\n");
      goto out;
    }

  if (os_waitset_detach(&e2).code != OS_OK)
    {
      printf("[FAIL] basic: detach e2 failed\n");
      goto out;
    }

  e2_bound = false;

  if (os_waitset_detach(&e3).code != OS_OK)
    {
      printf("[FAIL] basic: detach e3 failed\n");
      goto out;
    }

  e3_bound = false;

  res = os_waitset_get_state(&ws, &st);
  if (res.code != OS_OK || st.bound_count != 0u || st.ready_count != 0u ||
      st.active_waiters != 0u)
    {
      printf("[FAIL] basic: teardown state not clean (bound=%" PRIu32
             " ready=%" PRIu32 " waiters=%" PRIu32 ")\n",
             st.bound_count, st.ready_count, st.active_waiters);
      goto out;
    }

  res = os_waitset_destroy(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] basic: os_waitset_destroy failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  ws_init = false;
  rc = 0;
  printf("[PASS] waitset_test basic\n");

out:
  if (e3_bound)
    {
      (void)os_waitset_detach(&e3);
    }

  if (e2_bound)
    {
      (void)os_waitset_detach(&e2);
    }

  if (e1_bound)
    {
      (void)os_waitset_detach(&e1);
    }

  if (ws_init)
    {
      (void)os_waitset_destroy(&ws);
    }

  return rc;
}

/* =========================================================================
 * Suite 2: oneshot
 * ========================================================================= */
static int cmd_oneshot(void)
{
  os_waitset ws;
  os_waitset_entry e_one;
  os_waitset_entry e_norm;
  os_waitset_event evs[4];
  os_result res;
  uint32_t ev_cnt = 0u;
  bool ws_init = false;
  bool one_bound = false;
  bool norm_bound = false;
  int rc = 1;

  memset(&ws, 0, sizeof(ws));
  memset(&e_one, 0, sizeof(e_one));
  memset(&e_norm, 0, sizeof(e_norm));
  memset(evs, 0, sizeof(evs));

  res = os_waitset_init(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: init failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  ws_init = true;

  res = os_waitset_attach_signal(&ws, &e_one, WS_KEY_ONE,
                                 (uint32_t)OS_WAITSET_FLAG_ONESHOT);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: attach e_one failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  one_bound = true;

  res = os_waitset_attach_signal(&ws, &e_norm, WS_KEY_NORM,
                                 (uint32_t)OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: attach e_norm failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  norm_bound = true;

  /* 1. First trigger delivers event and auto-disarms e_one */
  if (os_waitset_user_signal(&e_one, UINT32_C(0x01)).code != OS_OK)
    {
      printf("[FAIL] oneshot: initial signal failed\n");
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].user_key != WS_KEY_ONE || evs[0].events != UINT32_C(0x01))
    {
      printf("[FAIL] oneshot: first delivery failed (code=%u cnt=%" PRIu32
             " ev=0x%" PRIx32 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].events);
      goto out;
    }

  /* 2. Accumulate bits while disarmed; only e_norm may be delivered */
  if (os_waitset_user_signal(&e_one, UINT32_C(0x02)).code != OS_OK ||
      os_waitset_user_signal(&e_one, UINT32_C(0x08)).code != OS_OK ||
      os_waitset_user_signal(&e_one, UINT32_C(0x10)).code != OS_OK ||
      os_waitset_user_signal(&e_norm, UINT32_C(0x40)).code != OS_OK)
    {
      printf("[FAIL] oneshot: disarmed accumulation signals failed\n");
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].user_key != WS_KEY_NORM || evs[0].events != UINT32_C(0x40))
    {
      printf("[FAIL] oneshot: expected only e_norm while e_one disarmed (code=%u cnt=%" PRIu32
             " key=%" PRIu64 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].user_key);
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_TIMEOUT || ev_cnt != 0u)
    {
      printf("[FAIL] oneshot: disarmed e_one leaked before rearm (code=%u cnt=%" PRIu32 ")\n",
             (unsigned)res.code, ev_cnt);
      goto out;
    }

  /* 3. Rearm immediately delivers all accumulated bits (0x02|0x08|0x10=0x1A) */
  res = os_waitset_rearm(&e_one);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: rearm failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].user_key != WS_KEY_ONE ||
      evs[0].events != UINT32_C(0x1A))
    {
      printf("[FAIL] oneshot: post-rearm delivery mismatch (code=%u cnt=%" PRIu32
             " ev=0x%" PRIx32 " expected=0x1a)\n",
             (unsigned)res.code, ev_cnt, evs[0].events);
      goto out;
    }

  /* 4. Rearm with zero accumulated bits must not cause spurious wakeup */
  res = os_waitset_rearm(&e_one);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: empty rearm failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_TIMEOUT || ev_cnt != 0u)
    {
      printf("[FAIL] oneshot: empty rearm caused spurious event (code=%u cnt=%" PRIu32 ")\n",
             (unsigned)res.code, ev_cnt);
      goto out;
    }

  if (os_waitset_user_signal(&e_one, UINT32_C(0x80)).code != OS_OK)
    {
      printf("[FAIL] oneshot: post-rearm signal failed\n");
      goto out;
    }

  res = os_waitset_wait(&ws, evs, 4u, &ev_cnt, OS_DEADLINE_IMMEDIATE);
  if (res.code != OS_OK || ev_cnt != 1u ||
      evs[0].user_key != WS_KEY_ONE || evs[0].events != UINT32_C(0x80))
    {
      printf("[FAIL] oneshot: armed signal delivery failed (code=%u cnt=%" PRIu32
             " ev=0x%" PRIx32 ")\n",
             (unsigned)res.code, ev_cnt, evs[0].events);
      goto out;
    }

  if (os_waitset_detach(&e_norm).code != OS_OK)
    {
      printf("[FAIL] oneshot: detach e_norm failed\n");
      goto out;
    }

  norm_bound = false;

  if (os_waitset_detach(&e_one).code != OS_OK)
    {
      printf("[FAIL] oneshot: detach e_one failed\n");
      goto out;
    }

  one_bound = false;

  res = os_waitset_destroy(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] oneshot: destroy failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  ws_init = false;
  rc = 0;
  printf("[PASS] waitset_test oneshot\n");

out:
  if (norm_bound)
    {
      (void)os_waitset_detach(&e_norm);
    }

  if (one_bound)
    {
      (void)os_waitset_detach(&e_one);
    }

  if (ws_init)
    {
      (void)os_waitset_destroy(&ws);
    }

  return rc;
}

/* =========================================================================
 * Suite 3: multi (baton-pass relay + cross-thread abort)
 * ========================================================================= */
typedef struct multi_consumer_ctx
{
  os_waitset      *ws;
  uint32_t         timeout_ms;
  os_result        res;
  uint32_t         ev_cnt;
  os_waitset_event ev;
} multi_consumer_ctx;

typedef struct multi_producer_ctx
{
  os_waitset_entry *s1;
  os_waitset_entry *s2;
  os_result         r1;
  os_result         r2;
} multi_producer_ctx;

static pthread_addr_t multi_consumer_entry(pthread_addr_t arg)
{
  multi_consumer_ctx *ctx = (multi_consumer_ctx *)(uintptr_t)arg;

  ctx->ev_cnt = 99u;
  ctx->res = os_waitset_wait(ctx->ws, &ctx->ev, 1u, &ctx->ev_cnt,
                             OS_DEADLINE_MS(ctx->timeout_ms));
  return (pthread_addr_t)0;
}

static pthread_addr_t multi_producer_entry(pthread_addr_t arg)
{
  multi_producer_ctx *ctx = (multi_producer_ctx *)(uintptr_t)arg;

  ctx->r1 = os_waitset_user_signal(ctx->s1, UINT32_C(0x11));
  ctx->r2 = os_waitset_user_signal(ctx->s2, UINT32_C(0x22));
  return (pthread_addr_t)0;
}

static int cmd_multi(void)
{
  os_waitset ws;
  os_waitset_entry s1;
  os_waitset_entry s2;
  os_waitset_state st;
  multi_consumer_ctx c1;
  multi_consumer_ctx c2;
  multi_producer_ctx prod;
  pthread_t th_c1;
  pthread_t th_c2;
  pthread_t th_prod;
  bool c1_live = false;
  bool c2_live = false;
  bool prod_live = false;
  bool ws_init = false;
  bool s1_bound = false;
  bool s2_bound = false;
  os_result res;
  bool got_m1 = false;
  bool got_m2 = false;
  int rc = 1;

  memset(&ws, 0, sizeof(ws));
  memset(&s1, 0, sizeof(s1));
  memset(&s2, 0, sizeof(s2));
  memset(&st, 0, sizeof(st));
  memset(&c1, 0, sizeof(c1));
  memset(&c2, 0, sizeof(c2));
  memset(&prod, 0, sizeof(prod));

  res = os_waitset_init(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] multi: init failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  ws_init = true;

  if (os_waitset_attach_signal(&ws, &s1, WS_KEY_M1, OS_WAITSET_FLAG_NONE).code != OS_OK)
    {
      printf("[FAIL] multi: attach s1 failed\n");
      goto out;
    }

  s1_bound = true;

  if (os_waitset_attach_signal(&ws, &s2, WS_KEY_M2, OS_WAITSET_FLAG_NONE).code != OS_OK)
    {
      printf("[FAIL] multi: attach s2 failed\n");
      goto out;
    }

  s2_bound = true;

  /* Part A: 2 concurrent consumers (max_events=1) + producer emitting 2 signals */
  c1.ws = &ws;
  c1.timeout_ms = 1500u;
  c2.ws = &ws;
  c2.timeout_ms = 1500u;

  if (pthread_create(&th_c1, NULL, multi_consumer_entry,
                     (pthread_addr_t)(uintptr_t)&c1) != 0)
    {
      printf("[FAIL] multi: pthread_create(c1) failed\n");
      goto out;
    }

  c1_live = true;

  if (pthread_create(&th_c2, NULL, multi_consumer_entry,
                     (pthread_addr_t)(uintptr_t)&c2) != 0)
    {
      printf("[FAIL] multi: pthread_create(c2) failed\n");
      goto out;
    }

  c2_live = true;

  if (wait_for_active_waiters(&ws, 2u, 1000u) != 0)
    {
      printf("[FAIL] multi: timed out waiting for 2 active consumers\n");
      goto out;
    }

  prod.s1 = &s1;
  prod.s2 = &s2;
  if (pthread_create(&th_prod, NULL, multi_producer_entry,
                     (pthread_addr_t)(uintptr_t)&prod) != 0)
    {
      printf("[FAIL] multi: pthread_create(prod) failed\n");
      goto out;
    }

  prod_live = true;

  (void)pthread_join(th_prod, NULL);
  prod_live = false;
  (void)pthread_join(th_c1, NULL);
  c1_live = false;
  (void)pthread_join(th_c2, NULL);
  c2_live = false;

  if (prod.r1.code != OS_OK || prod.r2.code != OS_OK)
    {
      printf("[FAIL] multi: producer signal failed (r1=%u r2=%u)\n",
             (unsigned)prod.r1.code, (unsigned)prod.r2.code);
      goto out;
    }

  if (c1.res.code != OS_OK || c1.ev_cnt != 1u ||
      c2.res.code != OS_OK || c2.ev_cnt != 1u)
    {
      printf("[FAIL] multi: consumer harvest failed (c1=%u/%" PRIu32
             " c2=%u/%" PRIu32 ")\n",
             (unsigned)c1.res.code, c1.ev_cnt,
             (unsigned)c2.res.code, c2.ev_cnt);
      goto out;
    }

  if ((c1.ev.user_key == WS_KEY_M1 && c1.ev.events == UINT32_C(0x11)) ||
      (c2.ev.user_key == WS_KEY_M1 && c2.ev.events == UINT32_C(0x11)))
    {
      got_m1 = true;
    }

  if ((c1.ev.user_key == WS_KEY_M2 && c1.ev.events == UINT32_C(0x22)) ||
      (c2.ev.user_key == WS_KEY_M2 && c2.ev.events == UINT32_C(0x22)))
    {
      got_m2 = true;
    }

  if (!got_m1 || !got_m2)
    {
      printf("[FAIL] multi: relay event mismatch (c1=%" PRIu64 "/0x%" PRIx32
             " c2=%" PRIu64 "/0x%" PRIx32 ")\n",
             c1.ev.user_key, c1.ev.events, c2.ev.user_key, c2.ev.events);
      goto out;
    }

  /* Part B: cross-thread os_waitset_abort() wakes blocked consumers with OS_CANCELLED */
  memset(&c1, 0, sizeof(c1));
  memset(&c2, 0, sizeof(c2));
  c1.ws = &ws;
  c1.timeout_ms = 2000u;
  c2.ws = &ws;
  c2.timeout_ms = 2000u;

  if (pthread_create(&th_c1, NULL, multi_consumer_entry,
                     (pthread_addr_t)(uintptr_t)&c1) != 0)
    {
      printf("[FAIL] multi: pthread_create(abort c1) failed\n");
      goto out;
    }

  c1_live = true;

  if (pthread_create(&th_c2, NULL, multi_consumer_entry,
                     (pthread_addr_t)(uintptr_t)&c2) != 0)
    {
      printf("[FAIL] multi: pthread_create(abort c2) failed\n");
      goto out;
    }

  c2_live = true;

  if (wait_for_active_waiters(&ws, 2u, 1000u) != 0)
    {
      printf("[FAIL] multi: timed out waiting for 2 abortable consumers\n");
      goto out;
    }

  /* Fail-closed destroy while waiters are active */
  res = os_waitset_destroy(&ws);
  if (res.code != OS_BUSY)
    {
      printf("[FAIL] multi: destroy with active waiters expected OS_BUSY, got %u\n",
             (unsigned)res.code);
      goto out;
    }

  res = os_waitset_abort(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] multi: os_waitset_abort failed (code=%u)\n",
             (unsigned)res.code);
      goto out;
    }

  (void)pthread_join(th_c1, NULL);
  c1_live = false;
  (void)pthread_join(th_c2, NULL);
  c2_live = false;

  if (c1.res.code != OS_CANCELLED || c1.ev_cnt != 0u ||
      c2.res.code != OS_CANCELLED || c2.ev_cnt != 0u)
    {
      printf("[FAIL] multi: abort expected OS_CANCELLED/0, got c1=%u/%" PRIu32
             " c2=%u/%" PRIu32 "\n",
             (unsigned)c1.res.code, c1.ev_cnt,
             (unsigned)c2.res.code, c2.ev_cnt);
      goto out;
    }

  /* Part C: 4-step clean teardown */
  if (os_waitset_reset_abort(&ws).code != OS_OK)
    {
      printf("[FAIL] multi: reset_abort failed\n");
      goto out;
    }

  if (os_waitset_detach(&s2).code != OS_OK)
    {
      printf("[FAIL] multi: detach s2 failed\n");
      goto out;
    }

  s2_bound = false;

  if (os_waitset_detach(&s1).code != OS_OK)
    {
      printf("[FAIL] multi: detach s1 failed\n");
      goto out;
    }

  s1_bound = false;

  res = os_waitset_get_state(&ws, &st);
  if (res.code != OS_OK || st.bound_count != 0u || st.active_waiters != 0u ||
      st.ready_count != 0u || st.aborted)
    {
      printf("[FAIL] multi: unclean teardown state (bound=%" PRIu32
             " waiters=%" PRIu32 " ready=%" PRIu32 ")\n",
             st.bound_count, st.active_waiters, st.ready_count);
      goto out;
    }

  res = os_waitset_destroy(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] multi: destroy failed (code=%u)\n", (unsigned)res.code);
      goto out;
    }

  ws_init = false;
  rc = 0;
  printf("[PASS] waitset_test multi\n");

out:
  if (ws_init && (c1_live || c2_live))
    {
      (void)os_waitset_abort(&ws);
    }

  if (prod_live)
    {
      (void)pthread_join(th_prod, NULL);
    }

  if (c1_live)
    {
      (void)pthread_join(th_c1, NULL);
    }

  if (c2_live)
    {
      (void)pthread_join(th_c2, NULL);
    }

  if (s2_bound)
    {
      (void)os_waitset_detach(&s2);
    }

  if (s1_bound)
    {
      (void)os_waitset_detach(&s1);
    }

  if (ws_init)
    {
      (void)os_waitset_destroy(&ws);
    }

  return rc;
}

/* =========================================================================
 * Suite 4: hw (Real-Silicon Single-Thread Reactor)
 * ========================================================================= */
typedef struct hw_stop_helper_ctx
{
  os_waitset_entry *stop_sig;
  uint32_t          delay_us;
  os_result         sig_res;
} hw_stop_helper_ctx;

static pthread_addr_t hw_stop_helper_entry(pthread_addr_t arg)
{
  hw_stop_helper_ctx *ctx = (hw_stop_helper_ctx *)(uintptr_t)arg;

  os_typed_sleep_us(ctx->delay_us);
  ctx->sig_res = os_waitset_user_signal(ctx->stop_sig,
                                        WAITSET_TEST_HW_STOP_BIT);
  return (pthread_addr_t)0;
}

static int cmd_hw(void)
{
  os_waitset ws;
  os_waitset_entry stop_sig;
  os_waitset_event evs[8];
  os_waitset_state st;
  hw_stop_helper_ctx helper_ctx;
  pthread_t helper_th;
  os_result res;
  uint64_t t0_ns = 0u;
  uint64_t elapsed_us = 0u;
  uint32_t timer_events = 0u;
  uint32_t key0_events = 0u;
  uint32_t wkup_events = 0u;
  uint32_t rtc_events = 0u;
  uint32_t watch_count = 0u;
  uint32_t ev_cnt = 0u;
  uint32_t i = 0u;
  bool ws_init = false;
  bool stop_bound = false;
  bool helper_live = false;
  bool stop_received = false;
  bool loop_ok = true;
  bool teardown_ok = true;
  int rc = 1;

#ifdef CONFIG_OS_TIMER
  os_timer timer_h = OS_TIMER_INVALID;
  os_timer_info tinfo;
  os_waitset_timer w_tim;
  bool timer_open = false;
  bool timer_bound = false;
  bool timer_started = false;
#endif

#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_KEY0)
  os_gpio key0_h = OS_GPIO_INVALID;
  os_waitset_gpio w_key0;
  bool key0_open = false;
  bool key0_bound = false;
#endif

#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_WKUP)
  os_gpio wkup_h = OS_GPIO_INVALID;
  os_waitset_gpio w_wkup;
  bool wkup_open = false;
  bool wkup_bound = false;
#endif

#ifdef CONFIG_OS_RTC
  os_rtc rtc_h = OS_RTC_INVALID;
  os_waitset_rtc w_rtc;
  bool rtc_open = false;
  bool rtc_bound = false;
#endif

  memset(&ws, 0, sizeof(ws));
  memset(&stop_sig, 0, sizeof(stop_sig));
  memset(evs, 0, sizeof(evs));
  memset(&st, 0, sizeof(st));
  memset(&helper_ctx, 0, sizeof(helper_ctx));

#ifdef CONFIG_OS_TIMER
  memset(&tinfo, 0, sizeof(tinfo));
  memset(&w_tim, 0, sizeof(w_tim));
#endif
#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_KEY0)
  memset(&w_key0, 0, sizeof(w_key0));
#endif
#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_WKUP)
  memset(&w_wkup, 0, sizeof(w_wkup));
#endif
#ifdef CONFIG_OS_RTC
  memset(&w_rtc, 0, sizeof(w_rtc));
#endif

  res = os_waitset_init(&ws);
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: os_waitset_init failed (code=%u)\n",
             (unsigned)res.code);
      goto teardown;
    }

  ws_init = true;

  /* 1. Attach cross-thread software stop signal */
  res = os_waitset_attach_signal(&ws, &stop_sig, WS_KEY_STOP,
                                 (uint32_t)OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: attach stop_sig failed (code=%u)\n",
             (unsigned)res.code);
      goto teardown;
    }

  stop_bound = true;
  watch_count++;

  /* 2. Primary automated hardware source: TIM5 timer0 (20 ms periodic) */
#ifdef CONFIG_OS_TIMER
#  ifdef OS_ALIAS_TIMER
  res = os_timer_open(OS_ALIAS_TIMER, &timer_h);
#  else
  res = os_timer_open_path("/dev/typed/timer0", &timer_h);
#  endif
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: os_timer_open(timer0) failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      goto teardown;
    }

  timer_open = true;

  res = os_timer_get_info(timer_h, &tinfo);
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: os_timer_get_info failed (code=%u)\n",
             (unsigned)res.code);
      goto teardown;
    }

  res = os_waitset_timer_bind(&ws, &w_tim, timer_h,
                              (uint32_t)OS_TIMER_EV_EXPIRE,
                              WS_KEY_TIMER, (uint32_t)OS_WAITSET_FLAG_NONE);
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: os_waitset_timer_bind failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      goto teardown;
    }

  timer_bound = true;
  watch_count++;
#endif

  /* 3. Optional GPIO EXTI button watches (never fail if button not pressed) */
#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_KEY0)
  res = os_gpio_open(OS_ALIAS_KEY0, &key0_h);
  if (res.code == OS_OK)
    {
      key0_open = true;
      res = os_waitset_gpio_bind(&ws, &w_key0, key0_h,
                                 (uint32_t)OS_GPIO_EDGE_ACTIVATE,
                                 WS_KEY_KEY0, (uint32_t)OS_WAITSET_FLAG_NONE);
      if (res.code == OS_OK)
        {
          key0_bound = true;
          watch_count++;
        }
    }
#endif

#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_WKUP)
  res = os_gpio_open(OS_ALIAS_WKUP, &wkup_h);
  if (res.code == OS_OK)
    {
      wkup_open = true;
      res = os_waitset_gpio_bind(&ws, &w_wkup, wkup_h,
                                 (uint32_t)OS_GPIO_EDGE_ACTIVATE,
                                 WS_KEY_WKUP, (uint32_t)OS_WAITSET_FLAG_NONE);
      if (res.code == OS_OK)
        {
          wkup_bound = true;
          watch_count++;
        }
    }
#endif

  /* 4. Optional RTC multi-watcher alarm watch (non-destructive) */
#ifdef CONFIG_OS_RTC
#  ifdef OS_ALIAS_RTC
  res = os_rtc_open(OS_ALIAS_RTC, &rtc_h);
#  else
  res = os_rtc_open_path("/dev/typed/rtc0", &rtc_h);
#  endif
  if (res.code == OS_OK)
    {
      rtc_open = true;
      res = os_waitset_rtc_bind(&ws, &w_rtc, rtc_h,
                                (uint32_t)OS_RTC_EV_ALARM_0,
                                WS_KEY_RTC, (uint32_t)OS_WAITSET_FLAG_NONE);
      if (res.code == OS_OK)
        {
          rtc_bound = true;
          watch_count++;
        }
    }
#endif

  /* Start live periodic hardware timer after binding */
#ifdef CONFIG_OS_TIMER
  res = tinfo.period_mutable
          ? os_timer_start_periodic(timer_h, WAITSET_TEST_TIMER_PERIOD_NS)
          : os_timer_start(timer_h);
  if (res.code != OS_OK)
    {
      printf("[FAIL] hw: os_timer_start_periodic(20ms) failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      goto teardown;
    }

  timer_started = true;
#endif

  /* Launch helper pthread to stop the single-thread Reactor after ~120 ms */
  helper_ctx.stop_sig = &stop_sig;
  helper_ctx.delay_us = WAITSET_TEST_HW_STOP_US;
  t0_ns = os_typed_now_ns();

  if (pthread_create(&helper_th, NULL, hw_stop_helper_entry,
                     (pthread_addr_t)(uintptr_t)&helper_ctx) != 0)
    {
      printf("[FAIL] hw: pthread_create(stop_helper) failed\n");
      goto teardown;
    }

  helper_live = true;

  /* Single-thread Reactor loop multiplexing all attached hardware + SW sources */
  while (!stop_received)
    {
      res = os_waitset_wait(&ws, evs, 8u, &ev_cnt, OS_DEADLINE_MS(500));
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_wait failed (code=%u)\n",
                 (unsigned)res.code);
          loop_ok = false;
          break;
        }

      for (i = 0u; i < ev_cnt; i++)
        {
          if (evs[i].source_kind == (uint32_t)OS_FAMILY_TIMER &&
              evs[i].user_key == WS_KEY_TIMER &&
              (evs[i].events & (uint32_t)OS_TIMER_EV_EXPIRE) != 0u)
            {
              timer_events++;
            }
          else if (evs[i].source_kind == (uint32_t)OS_FAMILY_GPIO &&
                   evs[i].user_key == WS_KEY_KEY0)
            {
              key0_events++;
            }
          else if (evs[i].source_kind == (uint32_t)OS_FAMILY_GPIO &&
                   evs[i].user_key == WS_KEY_WKUP)
            {
              wkup_events++;
            }
          else if (evs[i].source_kind == (uint32_t)OS_FAMILY_RTC &&
                   evs[i].user_key == WS_KEY_RTC)
            {
              rtc_events++;
            }
          else if (evs[i].source_kind == (uint32_t)OS_WAITSET_SOURCE_SIGNAL &&
                   evs[i].user_key == WS_KEY_STOP &&
                   (evs[i].events & WAITSET_TEST_HW_STOP_BIT) != 0u)
            {
              stop_received = true;
            }
        }

      if ((os_typed_now_ns() - t0_ns) > UINT64_C(2000000000))
        {
          printf("[FAIL] hw: reactor loop exceeded 2s safety deadline\n");
          loop_ok = false;
          break;
        }
    }

  elapsed_us = (os_typed_now_ns() - t0_ns) / UINT64_C(1000);

teardown:
#ifdef CONFIG_OS_TIMER
  if (timer_started)
    {
      (void)os_timer_stop(timer_h);
    }
#endif

  /* Quiesce helper producer thread before detaching stop_sig / destroying ws */
  if (helper_live)
    {
      (void)pthread_join(helper_th, NULL);
      helper_live = false;
    }

#ifdef CONFIG_OS_RTC
  if (rtc_bound)
    {
      res = os_waitset_rtc_unbind(&w_rtc);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_rtc_unbind failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  if (rtc_open)
    {
      (void)os_rtc_close(rtc_h, OS_DEADLINE_MS(WAITSET_TEST_CLOSE_MS));
    }
#endif

#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_WKUP)
  if (wkup_bound)
    {
      res = os_waitset_gpio_unbind(&w_wkup);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_gpio_unbind(wkup) failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  if (wkup_open)
    {
      (void)os_gpio_close(wkup_h, OS_DEADLINE_MS(WAITSET_TEST_CLOSE_MS));
    }
#endif

#if defined(CONFIG_OS_GPIO) && defined(OS_ALIAS_KEY0)
  if (key0_bound)
    {
      res = os_waitset_gpio_unbind(&w_key0);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_gpio_unbind(key0) failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  if (key0_open)
    {
      (void)os_gpio_close(key0_h, OS_DEADLINE_MS(WAITSET_TEST_CLOSE_MS));
    }
#endif

#ifdef CONFIG_OS_TIMER
  if (timer_bound)
    {
      res = os_waitset_timer_unbind(&w_tim);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_timer_unbind failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  if (timer_open)
    {
      (void)os_timer_close(timer_h, OS_DEADLINE_MS(WAITSET_TEST_CLOSE_MS));
    }
#endif

  if (stop_bound)
    {
      res = os_waitset_detach(&stop_sig);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_detach(stop_sig) failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  if (ws_init)
    {
      res = os_waitset_get_state(&ws, &st);
      if (res.code != OS_OK || st.bound_count != 0u || st.active_waiters != 0u)
        {
          printf("[FAIL] hw: non-zero teardown state (bound=%" PRIu32
                 " waiters=%" PRIu32 ")\n",
                 st.bound_count, st.active_waiters);
          teardown_ok = false;
        }

      res = os_waitset_destroy(&ws);
      if (res.code != OS_OK)
        {
          printf("[FAIL] hw: os_waitset_destroy failed (code=%u)\n",
                 (unsigned)res.code);
          teardown_ok = false;
        }
    }

  printf("waitset_test hw: elapsed=%" PRIu64 " us watches=%" PRIu32
         " timer_ev=%" PRIu32 " stop_sig=%u key0_ev=%" PRIu32
         " wkup_ev=%" PRIu32 " rtc_ev=%" PRIu32 "\n",
         elapsed_us, watch_count, timer_events,
         stop_received ? 1u : 0u, key0_events, wkup_events, rtc_events);

  if (loop_ok && teardown_ok && stop_received &&
      helper_ctx.sig_res.code == OS_OK
#ifdef CONFIG_OS_TIMER
      && timer_events >= WAITSET_TEST_MIN_TIMER_EV
#endif
      )
    {
      rc = 0;
      printf("[PASS] waitset_test hw\n");
    }
  else
    {
      printf("[FAIL] waitset_test hw (loop=%u teardown=%u stop=%u sig=%u timer_ev=%" PRIu32 ")\n",
             loop_ok ? 1u : 0u,
             teardown_ok ? 1u : 0u,
             stop_received ? 1u : 0u,
             (unsigned)helper_ctx.sig_res.code,
             timer_events);
    }

  return rc;
}

static int cmd_all(void)
{
  uint32_t passed = 0u;

  if (cmd_basic() == 0)
    {
      passed++;
    }

  if (cmd_oneshot() == 0)
    {
      passed++;
    }

  if (cmd_multi() == 0)
    {
      passed++;
    }

  if (cmd_hw() == 0)
    {
      passed++;
    }

  if (passed == 4u)
    {
      printf("[PASS] waitset_test all (4/4 suites passed)\n");
      return 0;
    }

  printf("[FAIL] waitset_test all (%" PRIu32 "/4 suites passed)\n", passed);
  return 1;
}

int main(int argc, char *argv[])
{
  const char *cmd;

  if (argc < 2)
    {
      waitset_test_usage();
      return 1;
    }

  cmd = argv[1];

  if (strcmp(cmd, "basic") == 0)
    {
      return cmd_basic();
    }

  if (strcmp(cmd, "oneshot") == 0)
    {
      return cmd_oneshot();
    }

  if (strcmp(cmd, "multi") == 0)
    {
      return cmd_multi();
    }

  if (strcmp(cmd, "hw") == 0)
    {
      return cmd_hw();
    }

  if (strcmp(cmd, "all") == 0)
    {
      return cmd_all();
    }

  waitset_test_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("waitset_test: CONFIG_TYPED_DRIVER_FRAMEWORK is not enabled.\n");
  return 1;
}

#endif /* CONFIG_TYPED_DRIVER_FRAMEWORK */
