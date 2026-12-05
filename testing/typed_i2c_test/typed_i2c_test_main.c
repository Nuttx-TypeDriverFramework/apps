/* NSH diagnostic & regression utility for OS_FAMILY_I2C */
#include <nuttx/config.h>
#include <nuttx/typed/i2c.h>
#include <nuttx/typed/types.h>

#include <errno.h>
#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define I2C_TEST_DEFAULT_BUS  "/dev/typed/i2c3"
#define I2C_TEST_MAX_BUF      512u
#define I2C_TEST_TIMEOUT_MS   500u

static uint8_t g_i2c_io_buf[I2C_TEST_MAX_BUF];

static const char *i2c_detail_name(os_i2c_error_detail d)
{
  switch (d)
    {
      case OS_I2C_ERR_NONE:                  return "NONE";
      case OS_I2C_ERR_NACK_ADDR:             return "NACK_ADDR";
      case OS_I2C_ERR_NACK_DATA:             return "NACK_DATA";
      case OS_I2C_ERR_ARBITRATION_LOST:      return "ARLO";
      case OS_I2C_ERR_BUS_ERROR:             return "BERR";
      case OS_I2C_ERR_OVERRUN:               return "OVR";
      case OS_I2C_ERR_BUS_STUCK:             return "BUS_STUCK";
      case OS_I2C_ERR_CLOCK_STRETCH_TIMEOUT: return "CLK_STRETCH_TIMEOUT";
      case OS_I2C_ERR_DMA:                   return "DMA";
      default:                               return "UNKNOWN";
    }
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  typed_i2c_test info [bus]\n");
  printf("  typed_i2c_test scan [bus]\n");
  printf("  typed_i2c_test read [bus] <addr> <reg> <len>\n");
  printf("  typed_i2c_test write [bus] <addr> <reg> [hex...]\n");
  printf("  typed_i2c_test recover [bus]\n");
  printf("Default bus: %s (short names like 'i2c3' resolve under /dev/typed/)\n",
         I2C_TEST_DEFAULT_BUS);
}

static void format_bus_path(const char *arg, char *out, size_t out_cap)
{
  if (arg == NULL || arg[0] == '\0')
    {
      snprintf(out, out_cap, "%s", I2C_TEST_DEFAULT_BUS);
    }
  else if (arg[0] == '/')
    {
      snprintf(out, out_cap, "%s", arg);
    }
  else
    {
      snprintf(out, out_cap, "/dev/typed/%s", arg);
    }
}

static bool parse_u32(const char *s, int base, uint32_t *out)
{
  char *end = NULL;
  unsigned long v;

  if (s == NULL || s[0] == '\0' || out == NULL)
    {
      return false;
    }

  errno = 0;
  v = strtoul(s, &end, base);
  if (errno != 0 || end == s || *end != '\0' || v > UINT32_MAX)
    {
      return false;
    }

  *out = (uint32_t)v;
  return true;
}

static bool is_bus_spec(const char *s)
{
  uint32_t tmp;

  if (s == NULL || s[0] == '\0')
    {
      return false;
    }

  if (s[0] == '/')
    {
      return true;
    }

  return !parse_u32(s, 0, &tmp);
}

static os_result open_bus_slave(const char *path, uint16_t addr, os_i2c *out)
{
  os_i2c_slave_config slave = { .addr = addr };
  return os_i2c_open_path(path, &slave, out);
}

static int cmd_info(const char *bus_path)
{
  os_i2c i2c = OS_I2C_INVALID;
  os_i2c_info info;
  os_i2c_state state;
  os_result res;

  res = open_bus_slave(bus_path, 0x08u, &i2c);
  if (res.code != OS_OK)
    {
      printf("open %s failed: code=%u detail=%s\n",
             bus_path, (unsigned)res.code,
             i2c_detail_name(os_i2c_result_detail(res)));
      return 1;
    }

  res = os_i2c_get_info(i2c, &info);
  if (res.code == OS_OK)
    {
      res = os_i2c_get_state(i2c, &state);
    }

  (void)os_i2c_close(i2c, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));

  if (res.code != OS_OK)
    {
      printf("query %s failed: code=%u\n", bus_path, (unsigned)res.code);
      return 1;
    }

  printf("I2C bus: %s\n", bus_path);
  printf("  speed_hz:        %" PRIu32 "\n", info.speed_hz);
  printf("  auto_recover:    %s\n", info.auto_recover ? "true" : "false");
  printf("  bus_busy:        %s\n", state.bus_busy ? "true" : "false");
  printf("  tx_count:        %" PRIu32 "\n", state.tx_count);
  printf("  nack_addr_count: %" PRIu32 "\n", state.nack_addr_count);
  printf("  nack_data_count: %" PRIu32 "\n", state.nack_data_count);
  printf("  arlo_count:      %" PRIu32 "\n", state.arlo_count);
  printf("  berr_count:      %" PRIu32 "\n", state.berr_count);
  printf("  timeout_count:   %" PRIu32 "\n", state.timeout_count);
  printf("  recover_count:   %" PRIu32 "\n", state.recover_count);
  return 0;
}

static int cmd_scan(const char *bus_path)
{
  uint32_t found = 0u;
  uint32_t row;

  printf("Scanning %s (7-bit addresses 0x08..0x77):\n", bus_path);
  printf("     0  1  2  3  4  5  6  7  8  9  a  b  c  d  e  f\n");

  for (row = 0u; row < 0x80u; row += 16u)
    {
      uint32_t col;

      printf("%02" PRIx32 ":", row);
      for (col = 0u; col < 16u; col++)
        {
          uint16_t addr = (uint16_t)(row + col);
          os_i2c i2c = OS_I2C_INVALID;
          os_result res;

          if (addr < 0x08u || addr > 0x77u)
            {
              printf("   ");
              continue;
            }

          res = open_bus_slave(bus_path, addr, &i2c);
          if (res.code != OS_OK)
            {
              printf(" !!");
              continue;
            }

          res = os_i2c_probe(i2c, OS_DEADLINE_MS(50));
          (void)os_i2c_close(i2c, OS_DEADLINE_MS(50));

          if (res.code == OS_OK)
            {
              printf(" %02x", (unsigned)addr);
              found++;
            }
          else if (os_i2c_result_detail(res) == OS_I2C_ERR_NACK_ADDR)
            {
              printf(" --");
            }
          else
            {
              printf(" ER");
            }
        }
      printf("\n");
    }

  printf("Scan complete: %" PRIu32 " device(s) found.\n", found);
  return 0;
}

static int cmd_read(const char *bus_path,
                    uint16_t addr,
                    uint8_t reg,
                    uint32_t len)
{
  os_i2c i2c = OS_I2C_INVALID;
  os_result res;
  uint32_t i;

  if (len == 0u || len > I2C_TEST_MAX_BUF)
    {
      printf("len must be within 1..%u\n", (unsigned)I2C_TEST_MAX_BUF);
      return 1;
    }

  res = open_bus_slave(bus_path, addr, &i2c);
  if (res.code != OS_OK)
    {
      printf("open %s addr=0x%02x failed: code=%u\n",
             bus_path, (unsigned)addr, (unsigned)res.code);
      return 1;
    }

  memset(g_i2c_io_buf, 0, len);
  res = os_i2c_write_read(i2c,
                          &reg, 1u,
                          g_i2c_io_buf, len,
                          OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));
  (void)os_i2c_close(i2c, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));

  if (res.code != OS_OK)
    {
      printf("read %s 0x%02x reg=0x%02x len=%" PRIu32 " failed: code=%u detail=%s\n",
             bus_path, (unsigned)addr, (unsigned)reg, len,
             (unsigned)res.code, i2c_detail_name(os_i2c_result_detail(res)));
      return 1;
    }

  printf("Read %" PRIu32 " byte(s) from %s addr=0x%02x reg=0x%02x:\n",
         len, bus_path, (unsigned)addr, (unsigned)reg);
  for (i = 0u; i < len; i++)
    {
      if ((i % 16u) == 0u)
        {
          printf("  %04" PRIx32 ":", i);
        }
      printf(" %02x", (unsigned)g_i2c_io_buf[i]);
      if ((i % 16u) == 15u || i + 1u == len)
        {
          printf("\n");
        }
    }

  return 0;
}

static int cmd_write(const char *bus_path,
                     uint16_t addr,
                     uint8_t reg,
                     const uint8_t *payload,
                     uint32_t payload_len)
{
  os_i2c i2c = OS_I2C_INVALID;
  os_result res;

  res = open_bus_slave(bus_path, addr, &i2c);
  if (res.code != OS_OK)
    {
      printf("open %s addr=0x%02x failed: code=%u\n",
             bus_path, (unsigned)addr, (unsigned)res.code);
      return 1;
    }

  if (payload_len == 0u)
    {
      res = os_i2c_write(i2c, &reg, 1u, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));
    }
  else
    {
      /* Exercise zero-copy NO_START chaining: [reg] + [payload] in one START..STOP */
      os_i2c_msg msgs[2] =
      {
        {
          .dir    = OS_I2C_DIR_WRITE,
          .flags  = OS_I2C_MSG_NONE,
          .tx_buf = &reg,
          .rx_buf = NULL,
          .len    = 1u
        },
        {
          .dir    = OS_I2C_DIR_WRITE,
          .flags  = OS_I2C_MSG_NO_START | OS_I2C_MSG_STOP,
          .tx_buf = payload,
          .rx_buf = NULL,
          .len    = payload_len
        }
      };
      res = os_i2c_transfer(i2c, msgs, 2u, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));
    }

  (void)os_i2c_close(i2c, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));

  if (res.code != OS_OK)
    {
      printf("write %s 0x%02x reg=0x%02x len=%" PRIu32 " failed: code=%u detail=%s\n",
             bus_path, (unsigned)addr, (unsigned)reg, payload_len,
             (unsigned)res.code, i2c_detail_name(os_i2c_result_detail(res)));
      return 1;
    }

  printf("Wrote reg=0x%02x + %" PRIu32 " byte(s) to %s addr=0x%02x OK.\n",
         (unsigned)reg, payload_len, bus_path, (unsigned)addr);
  return 0;
}

static int cmd_recover(const char *bus_path)
{
  os_i2c i2c = OS_I2C_INVALID;
  os_i2c_state state;
  os_result res;
  os_result sres;

  res = open_bus_slave(bus_path, 0x08u, &i2c);
  if (res.code != OS_OK)
    {
      printf("open %s failed: code=%u\n", bus_path, (unsigned)res.code);
      return 1;
    }

  res = os_i2c_recover_bus(i2c, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));
  sres = os_i2c_get_state(i2c, &state);
  (void)os_i2c_close(i2c, OS_DEADLINE_MS(I2C_TEST_TIMEOUT_MS));

  if (res.code != OS_OK)
    {
      printf("recover %s failed: code=%u detail=%s\n",
             bus_path, (unsigned)res.code,
             i2c_detail_name(os_i2c_result_detail(res)));
      return 1;
    }

  printf("Recovered %s OK (recover_count=%" PRIu32 ", bus_busy=%s).\n",
         bus_path,
         sres.code == OS_OK ? state.recover_count : 0u,
         (sres.code == OS_OK && state.bus_busy) ? "true" : "false");
  return 0;
}

int main(int argc, char *argv[])
{
  char bus_path[64];
  const char *cmd;

  if (argc < 2)
    {
      print_usage();
      return 1;
    }

  cmd = argv[1];

  if (strcmp(cmd, "info") == 0)
    {
      format_bus_path(argc >= 3 ? argv[2] : NULL, bus_path, sizeof(bus_path));
      return cmd_info(bus_path);
    }

  if (strcmp(cmd, "scan") == 0)
    {
      format_bus_path(argc >= 3 ? argv[2] : NULL, bus_path, sizeof(bus_path));
      return cmd_scan(bus_path);
    }

  if (strcmp(cmd, "recover") == 0)
    {
      format_bus_path(argc >= 3 ? argv[2] : NULL, bus_path, sizeof(bus_path));
      return cmd_recover(bus_path);
    }

  if (strcmp(cmd, "read") == 0)
    {
      int idx = 2;
      uint32_t addr_v;
      uint32_t reg_v;
      uint32_t len_v;

      if (argc >= 6 && is_bus_spec(argv[2]))
        {
          format_bus_path(argv[2], bus_path, sizeof(bus_path));
          idx = 3;
        }
      else
        {
          format_bus_path(NULL, bus_path, sizeof(bus_path));
        }

      if (argc < idx + 3 ||
          !parse_u32(argv[idx], 0, &addr_v) || addr_v < 0x08u || addr_v > 0x77u ||
          !parse_u32(argv[idx + 1], 0, &reg_v) || reg_v > 0xFFu ||
          !parse_u32(argv[idx + 2], 0, &len_v))
        {
          print_usage();
          return 1;
        }

      return cmd_read(bus_path, (uint16_t)addr_v, (uint8_t)reg_v, len_v);
    }

  if (strcmp(cmd, "write") == 0)
    {
      int idx = 2;
      uint32_t addr_v;
      uint32_t reg_v;
      uint32_t count = 0u;
      int i;

      if (argc >= 5 && is_bus_spec(argv[2]))
        {
          format_bus_path(argv[2], bus_path, sizeof(bus_path));
          idx = 3;
        }
      else
        {
          format_bus_path(NULL, bus_path, sizeof(bus_path));
        }

      if (argc < idx + 2 ||
          !parse_u32(argv[idx], 0, &addr_v) || addr_v < 0x08u || addr_v > 0x77u ||
          !parse_u32(argv[idx + 1], 0, &reg_v) || reg_v > 0xFFu)
        {
          print_usage();
          return 1;
        }

      for (i = idx + 2; i < argc; i++)
        {
          uint32_t b;
          if (count >= I2C_TEST_MAX_BUF)
            {
              printf("Too many payload bytes (max %u).\n",
                     (unsigned)I2C_TEST_MAX_BUF);
              return 1;
            }
          if (!parse_u32(argv[i], 16, &b) || b > 0xFFu)
            {
              printf("Invalid hex byte '%s'.\n", argv[i]);
              return 1;
            }
          g_i2c_io_buf[count++] = (uint8_t)b;
        }

      return cmd_write(bus_path, (uint16_t)addr_v, (uint8_t)reg_v,
                       g_i2c_io_buf, count);
    }

  print_usage();
  return 1;
}
