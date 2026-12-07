/* NSH built-in verification utility for OS_FAMILY_RNG (rng_test):
 *   - info            : print TRNG capabilities, kernel clock & telemetry
 *   - dump [bytes]    : odd/unaligned fill + read_u32/u64 + hex dump
 *   - stats [bytes]   : NIST Monobit, 256-bucket chi-square, Shannon entropy,
 *                       and zero 3-consecutive-word RCT stuck check
 *   - bench [bytes]   : throughput (MB/s), dual-pthread concurrency & close/
 *                       re-open parking cycle check
 *   - all             : run info, dump, stats, and bench sequentially
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* typed API calls, zero libm/printf-%f dependency, and zero large stack
 * temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_RNG
#  include <nuttx/typed/rng.h>
#endif

#include <inttypes.h>
#include <pthread.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_RNG

#define RNG_TEST_DEADLINE_MS      5000u
#define RNG_TEST_DUMP_DEF_BYTES   32u
#define RNG_TEST_DUMP_MAX_BYTES   256u
#define RNG_TEST_STATS_DEF_BYTES  16384u
#define RNG_TEST_STATS_MIN_BYTES  4096u
#define RNG_TEST_STATS_MAX_BYTES  65536u
#define RNG_TEST_STATS_CHUNK      1024u
#define RNG_TEST_BENCH_DEF_BYTES  65536u
#define RNG_TEST_BENCH_MIN_BYTES  4096u
#define RNG_TEST_BENCH_MAX_BYTES  262144u
#define RNG_TEST_PTHREAD_STACK    2048u
#define RNG_TEST_PTHREAD_ROUNDS   32u
#define RNG_TEST_PTHREAD_BYTES    512u

static void print_res_fail(const char *op_name, os_result res)
{
  printf("[FAIL] %s failed (code=%u domain=%u detail=%u)\n",
         op_name,
         (unsigned int)res.code,
         (unsigned int)res.domain,
         (unsigned int)os_rng_result_detail(res));
}

static os_result open_rng_dev(os_rng *out, const char **out_label)
{
#ifdef OS_ALIAS_RNG
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_RNG";
    }
  return os_rng_open(OS_ALIAS_RNG, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/rng0";
    }
  return os_rng_open_path("/dev/typed/rng0", out);
#endif
}

static bool parse_u32_range(const char *arg,
                            uint32_t lo,
                            uint32_t hi,
                            uint32_t *out)
{
  char *endp = NULL;
  unsigned long val;

  if (arg == NULL || arg[0] == '\0' || out == NULL)
    {
      return false;
    }

  val = strtoul(arg, &endp, 10);
  if (endp == arg || *endp != '\0' ||
      val < (unsigned long)lo || val > (unsigned long)hi)
    {
      return false;
    }

  *out = (uint32_t)val;
  return true;
}

/* Self-contained double sqrt & log2 (zero CONFIG_LIBM dependency) */
static double rng_sqrt(double x)
{
  double g;
  int i;

  if (x <= 0.0)
    {
      return 0.0;
    }

  g = x;
  for (i = 0; i < 32; i++)
    {
      g = 0.5 * (g + x / g);
    }
  return g;
}

static double rng_log2(double x)
{
  static const double k_inv_ln2 = 1.44269504088896340736;
  int exp2 = 0;
  double y;
  double y2;
  double term;
  double sum;
  int k;

  if (x <= 0.0)
    {
      return 0.0;
    }

  while (x >= 2.0)
    {
      x *= 0.5;
      exp2++;
    }
  while (x < 1.0)
    {
      x *= 2.0;
      exp2--;
    }

  /* ln(x) = 2 * sum_{k=0..7} y^(2k+1)/(2k+1), y = (x-1)/(x+1) in [0, 1/3] */
  y = (x - 1.0) / (x + 1.0);
  y2 = y * y;
  term = y;
  sum = 0.0;
  for (k = 1; k <= 15; k += 2)
    {
      sum += term / (double)k;
      term *= y2;
    }

  return (double)exp2 + 2.0 * sum * k_inv_ln2;
}

static uint32_t popcount8(uint8_t b)
{
  uint32_t c = 0u;
  while (b != 0u)
    {
      b = (uint8_t)(b & (uint8_t)(b - 1u));
      c++;
    }
  return c;
}

static void print_caps(uint32_t caps)
{
  bool first = true;

  if ((caps & OS_RNG_CAP_TRNG) != 0u)
    {
      printf("TRNG");
      first = false;
    }
  if ((caps & OS_RNG_CAP_HEALTH_MONITOR) != 0u)
    {
      printf("%sHEALTH_MONITOR", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_RNG_CAP_CLOCK_MONITOR) != 0u)
    {
      printf("%sCLOCK_MONITOR", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_RNG_CAP_FIPS_CONDITIONED) != 0u)
    {
      printf("%sFIPS_CONDITIONED", first ? "" : "|");
      first = false;
    }
  if (first)
    {
      printf("NONE");
    }
}

/* ---- Subcommand: info ---- */

static int cmd_info(void)
{
  os_rng h = OS_RNG_INVALID;
  const char *label = NULL;
  os_rng_info info;
  os_rng_state state;
  os_result res;

  res = open_rng_dev(&h, &label);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev", res);
      return 1;
    }

  res = os_rng_get_info(h, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_get_info", res);
      (void)os_rng_close(h, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
      return 1;
    }

  res = os_rng_get_state(h, &state);
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_get_state", res);
      (void)os_rng_close(h, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
      return 1;
    }

  printf("[INFO] RNG device=%s clock=%" PRIu32 " Hz word=%" PRIu32
         " B slice=%" PRIu32 " B\n",
         label != NULL ? label : "?",
         info.clock_hz,
         info.word_bytes,
         info.slice_bytes);
  printf("       caps=[");
  print_caps(info.caps);
  printf("] (FIPS_CONDITIONED=%u)\n",
         (unsigned int)((info.caps & OS_RNG_CAP_FIPS_CONDITIONED) != 0u ? 1u : 0u));
  printf("       state: sessions=%" PRIu32 " ops=%" PRIu64 " slices=%" PRIu64
         " bytes=%" PRIu64 " seed_err=%" PRIu32 " clk_err=%" PRIu32
         " err=%" PRIu32 " cancel=%" PRIu32 " timeout=%" PRIu32 "\n",
         state.open_sessions,
         state.op_count,
         state.slice_count,
         state.total_bytes,
         state.seed_error_count,
         state.clock_error_count,
         state.error_count,
         state.cancel_count,
         state.timeout_count);

  (void)os_rng_close(h, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  printf("[PASS] rng info\n");
  return 0;
}

/* ---- Subcommand: dump [bytes] ---- */

static int cmd_dump(int argc, char *argv[])
{
  static const size_t k_odd_lens[6] = { 1u, 3u, 5u, 7u, 15u, 32u };
  uint32_t dump_bytes = RNG_TEST_DUMP_DEF_BYTES;
  os_rng h = OS_RNG_INVALID;
  uint8_t *buf = NULL;
  uint32_t w32 = 0u;
  uint64_t w64 = 0u;
  os_result res;
  size_t i;
  size_t align_off;
  int ret = 1;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], 1u, RNG_TEST_DUMP_MAX_BYTES, &dump_bytes))
    {
      printf("[FAIL] rng dump: bytes must be in [1..%u]\n",
             (unsigned int)RNG_TEST_DUMP_MAX_BYTES);
      return 1;
    }

  buf = (uint8_t *)malloc((size_t)RNG_TEST_DUMP_MAX_BYTES + 8u);
  if (buf == NULL)
    {
      printf("[FAIL] rng dump: malloc failed\n");
      return 1;
    }

  res = open_rng_dev(&h, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev", res);
      goto cleanup;
    }

  /* Verify odd lengths & unaligned destination pointers (+0..+3) with canary guards */
  for (i = 0u; i < 6u; i++)
    {
      size_t len = k_odd_lens[i];
      for (align_off = 0u; align_off < 4u; align_off++)
        {
          uint8_t *dst = buf + 2u + align_off;
          dst[-1]  = 0xA5u;
          dst[len] = 0x5Au;
          res = os_rng_fill(h, dst, len, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("os_rng_fill(odd/unaligned)", res);
              goto cleanup;
            }
          if (dst[-1] != 0xA5u || dst[len] != 0x5Au)
            {
              printf("[FAIL] rng dump: buffer overrun on len=%zu align=+%zu\n",
                     len, align_off);
              goto cleanup;
            }
        }
    }

  res = os_rng_read_u32(h, &w32, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_read_u32", res);
      goto cleanup;
    }

  res = os_rng_read_u64(h, &w64, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_read_u64", res);
      goto cleanup;
    }

  res = os_rng_fill(h, buf, (size_t)dump_bytes, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_fill(dump)", res);
      goto cleanup;
    }

  printf("[INFO] read_u32=0x%08" PRIX32 " read_u64=0x%016" PRIX64 "\n", w32, w64);
  printf("[INFO] dump (%" PRIu32 " B):", dump_bytes);
  for (i = 0u; i < (size_t)dump_bytes; i++)
    {
      if ((i % 16u) == 0u)
        {
          printf("\n      ");
        }
      printf(" %02X", (unsigned int)buf[i]);
    }
  printf("\n[PASS] rng dump (odd/unaligned + read_u32/u64)\n");
  ret = 0;

cleanup:
  if (h.v != 0u)
    {
      (void)os_rng_close(h, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
    }
  free(buf);
  return ret;
}

/* ---- Subcommand: stats [bytes] ---- */

static int cmd_stats(int argc, char *argv[])
{
  uint32_t total_bytes = RNG_TEST_STATS_DEF_BYTES;
  os_rng h = OS_RNG_INVALID;
  uint8_t *chunk = NULL;
  uint32_t *hist = NULL;
  uint64_t ones = 0u;
  uint64_t n_bits;
  uint32_t prev_word = 0u;
  uint32_t repeat_run = 0u;
  uint32_t max_repeat_run = 0u;
  bool has_prev = false;
  uint32_t done = 0u;
  double expected_bucket;
  double chi2 = 0.0;
  double entropy = 0.0;
  double z_monobit;
  uint64_t z_x1000;
  uint64_t chi2_x100;
  uint64_t ent_x10000;
  bool ok_monobit;
  bool ok_chi2;
  bool ok_entropy;
  bool ok_rct;
  os_result res;
  uint32_t b;
  int ret = 1;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], RNG_TEST_STATS_MIN_BYTES,
                       RNG_TEST_STATS_MAX_BYTES, &total_bytes))
    {
      printf("[FAIL] rng stats: bytes must be in [%u..%u]\n",
             (unsigned int)RNG_TEST_STATS_MIN_BYTES,
             (unsigned int)RNG_TEST_STATS_MAX_BYTES);
      return 1;
    }

  /* Round down to 4-byte multiple for clean 32-bit RCT check */
  total_bytes &= ~UINT32_C(3);

  chunk = (uint8_t *)malloc(RNG_TEST_STATS_CHUNK);
  hist  = (uint32_t *)calloc(256u, sizeof(uint32_t));
  if (chunk == NULL || hist == NULL)
    {
      printf("[FAIL] rng stats: allocation failed\n");
      goto cleanup;
    }

  res = open_rng_dev(&h, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev", res);
      goto cleanup;
    }

  while (done < total_bytes)
    {
      uint32_t step = total_bytes - done;
      uint32_t i;

      if (step > RNG_TEST_STATS_CHUNK)
        {
          step = RNG_TEST_STATS_CHUNK;
        }

      res = os_rng_fill(h, chunk, (size_t)step, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("os_rng_fill(stats)", res);
          goto cleanup;
        }

      for (i = 0u; i < step; i++)
        {
          hist[chunk[i]]++;
          ones += popcount8(chunk[i]);
        }

      for (i = 0u; i + 4u <= step; i += 4u)
        {
          uint32_t w = 0u;
          memcpy(&w, chunk + i, sizeof(w));
          if (has_prev && w == prev_word)
            {
              repeat_run++;
              if (repeat_run > max_repeat_run)
                {
                  max_repeat_run = repeat_run;
                }
            }
          else
            {
              prev_word = w;
              has_prev = true;
              repeat_run = 0u;
            }
        }

      done += step;
    }

  n_bits = (uint64_t)total_bytes * UINT64_C(8);
  {
    int64_t diff = (int64_t)(UINT64_C(2) * ones) - (int64_t)n_bits;
    double abs_diff = (diff < 0) ? (double)(-diff) : (double)diff;
    z_monobit = abs_diff / rng_sqrt((double)n_bits);
  }

  expected_bucket = (double)total_bytes / 256.0;
  for (b = 0u; b < 256u; b++)
    {
      double d = (double)hist[b] - expected_bucket;
      chi2 += (d * d) / expected_bucket;
      if (hist[b] > 0u)
        {
          double p = (double)hist[b] / (double)total_bytes;
          entropy -= p * rng_log2(p);
        }
    }

  z_x1000    = (uint64_t)(z_monobit * 1000.0 + 0.5);
  chi2_x100  = (uint64_t)(chi2 * 100.0 + 0.5);
  ent_x10000 = (uint64_t)(entropy * 10000.0 + 0.5);

  ok_monobit = (z_monobit < 3.89);
  ok_chi2    = (chi2 >= 170.0 && chi2 <= 360.0);
  ok_entropy = (total_bytes >= 16384u) ? (entropy > 7.98) : (entropy > 7.90);
  ok_rct     = (max_repeat_run < 2u);

  printf("[INFO] rng stats (%" PRIu32 " B = %" PRIu64 " bits):\n", total_bytes, n_bits);
  printf("       monobit |z|=%" PRIu64 ".%03" PRIu64 " (<3.89: %s)\n",
         z_x1000 / 1000u, z_x1000 % 1000u, ok_monobit ? "OK" : "FAIL");
  printf("       chi2(df=255)=%" PRIu64 ".%02" PRIu64 " ([170..360]: %s)\n",
         chi2_x100 / 100u, chi2_x100 % 100u, ok_chi2 ? "OK" : "FAIL");
  printf("       entropy=%" PRIu64 ".%04" PRIu64 " bits/B (%s)\n",
         ent_x10000 / 10000u, ent_x10000 % 10000u, ok_entropy ? "OK" : "FAIL");
  printf("       max_32b_repeat_run=%" PRIu32 " (<2: %s)\n",
         max_repeat_run, ok_rct ? "OK" : "FAIL");

  if (!ok_monobit || !ok_chi2 || !ok_entropy || !ok_rct)
    {
      printf("[FAIL] rng stats failed statistical health gates\n");
      goto cleanup;
    }

  printf("[PASS] rng stats\n");
  ret = 0;

cleanup:
  if (h.v != 0u)
    {
      (void)os_rng_close(h, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
    }
  free(hist);
  free(chunk);
  return ret;
}

/* ---- Subcommand: bench [bytes] (throughput + dual-pthread + parking) ---- */

typedef struct rng_bench_worker_arg
{
  os_rng   handle;
  uint32_t rounds;
  bool     ok;
} rng_bench_worker_arg;

static void *rng_bench_worker(void *arg)
{
  rng_bench_worker_arg *a = (rng_bench_worker_arg *)arg;
  uint8_t *local_buf = (uint8_t *)malloc(RNG_TEST_PTHREAD_BYTES);
  uint32_t r;

  a->ok = false;
  if (local_buf == NULL)
    {
      return NULL;
    }

  a->ok = true;
  for (r = 0u; r < a->rounds; r++)
    {
      os_result res = os_rng_fill(a->handle,
                                  local_buf,
                                  RNG_TEST_PTHREAD_BYTES,
                                  OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          a->ok = false;
          break;
        }
    }

  free(local_buf);
  return NULL;
}

static int cmd_bench(int argc, char *argv[])
{
  uint32_t buf_bytes = RNG_TEST_BENCH_DEF_BYTES;
  os_rng h1 = OS_RNG_INVALID;
  os_rng h2 = OS_RNG_INVALID;
  os_rng_state st_before;
  os_rng_state st_after;
  uint8_t *buf = NULL;
  uint64_t t0;
  uint64_t elapsed_ns;
  uint64_t mbps_x100 = 0u;
  pthread_attr_t attr;
  pthread_t th1;
  pthread_t th2;
  rng_bench_worker_arg w1;
  rng_bench_worker_arg w2;
  uint32_t probe_word = 0u;
  os_result res;
  int ret = 1;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], RNG_TEST_BENCH_MIN_BYTES,
                       RNG_TEST_BENCH_MAX_BYTES, &buf_bytes))
    {
      printf("[FAIL] rng bench: bytes must be in [%u..%u]\n",
             (unsigned int)RNG_TEST_BENCH_MIN_BYTES,
             (unsigned int)RNG_TEST_BENCH_MAX_BYTES);
      return 1;
    }

  buf = (uint8_t *)malloc((size_t)buf_bytes);
  if (buf == NULL)
    {
      printf("[FAIL] rng bench: malloc(%" PRIu32 ") failed\n", buf_bytes);
      return 1;
    }

  res = open_rng_dev(&h1, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev(h1)", res);
      goto cleanup;
    }

  res = os_rng_get_state(h1, &st_before);
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_get_state(before)", res);
      goto cleanup;
    }

  /* 1. Single-thread throughput measurement */
  t0 = os_typed_now_ns();
  res = os_rng_fill(h1, buf, (size_t)buf_bytes, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  elapsed_ns = os_typed_now_ns() - t0;
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_fill(bench)", res);
      goto cleanup;
    }

  if (elapsed_ns > 0u)
    {
      mbps_x100 = (((uint64_t)buf_bytes * UINT64_C(100000000000)) /
                   UINT64_C(1048576)) / elapsed_ns;
    }

  /* 2. Dual-pthread concurrent extraction on 2 independent sessions */
  res = open_rng_dev(&h2, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev(h2)", res);
      goto cleanup;
    }

  w1.handle = h1;
  w1.rounds = RNG_TEST_PTHREAD_ROUNDS;
  w1.ok     = false;
  w2.handle = h2;
  w2.rounds = RNG_TEST_PTHREAD_ROUNDS;
  w2.ok     = false;

  pthread_attr_init(&attr);
  pthread_attr_setstacksize(&attr, RNG_TEST_PTHREAD_STACK);
  if (pthread_create(&th1, &attr, rng_bench_worker, &w1) != 0)
    {
      pthread_attr_destroy(&attr);
      printf("[FAIL] rng bench: pthread_create(1) failed\n");
      goto cleanup;
    }
  if (pthread_create(&th2, &attr, rng_bench_worker, &w2) != 0)
    {
      pthread_attr_destroy(&attr);
      (void)pthread_join(th1, NULL);
      printf("[FAIL] rng bench: pthread_create(2) failed\n");
      goto cleanup;
    }
  pthread_attr_destroy(&attr);

  (void)pthread_join(th1, NULL);
  (void)pthread_join(th2, NULL);
  if (!w1.ok || !w2.ok)
    {
      printf("[FAIL] rng bench: dual-pthread worker failed (w1=%u w2=%u)\n",
             (unsigned int)w1.ok, (unsigned int)w2.ok);
      goto cleanup;
    }

  /* 3. Close both sessions (1->0 clock park), re-open (0->1 unpark) & re-read */
  (void)os_rng_close(h2, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  h2 = OS_RNG_INVALID;
  (void)os_rng_close(h1, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  h1 = OS_RNG_INVALID;

  res = open_rng_dev(&h1, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_rng_dev(reopen)", res);
      goto cleanup;
    }

  res = os_rng_read_u32(h1, &probe_word, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_read_u32(post-park)", res);
      goto cleanup;
    }

  res = os_rng_get_state(h1, &st_after);
  if (res.code != OS_OK)
    {
      print_res_fail("os_rng_get_state(after)", res);
      goto cleanup;
    }

  if (st_after.error_count != st_before.error_count ||
      st_after.clock_error_count != st_before.clock_error_count)
    {
      printf("[FAIL] rng bench: hardware errors observed (err +%" PRIu32
             ", clk_err +%" PRIu32 ")\n",
             st_after.error_count - st_before.error_count,
             st_after.clock_error_count - st_before.clock_error_count);
      goto cleanup;
    }

  printf("[PASS] rng bench (%" PRIu32 " B): %" PRIu64 ".%02" PRIu64
         " MB/s (%" PRIu64 " us), 2-thread OK, park/reopen=0x%08" PRIX32
         ", seed_err=+%" PRIu32 " hw_err=0\n",
         buf_bytes,
         mbps_x100 / 100u, mbps_x100 % 100u,
         elapsed_ns / UINT64_C(1000),
         probe_word,
         st_after.seed_error_count - st_before.seed_error_count);
  ret = 0;

cleanup:
  if (h2.v != 0u)
    {
      (void)os_rng_close(h2, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
    }
  if (h1.v != 0u)
    {
      (void)os_rng_close(h1, OS_DEADLINE_MS(RNG_TEST_DEADLINE_MS));
    }
  free(buf);
  return ret;
}

/* ---- Subcommand: all ---- */

static int cmd_all(void)
{
  char *arg_dump[2]  = { "rng_test", "dump" };
  char *arg_stats[2] = { "rng_test", "stats" };
  char *arg_bench[2] = { "rng_test", "bench" };
  uint32_t failed = 0u;

  if (cmd_info() != 0)
    {
      failed++;
    }
  if (cmd_dump(2, arg_dump) != 0)
    {
      failed++;
    }
  if (cmd_stats(2, arg_stats) != 0)
    {
      failed++;
    }
  if (cmd_bench(2, arg_bench) != 0)
    {
      failed++;
    }

  if (failed != 0u)
    {
      printf("[FAIL] rng all: %" PRIu32 "/4 suites failed\n", failed);
      return 1;
    }

  printf("[PASS] rng all: 4/4 suites passed\n");
  return 0;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  rng_test info\n");
  printf("  rng_test dump [bytes]\n");
  printf("  rng_test stats [bytes]\n");
  printf("  rng_test bench [bytes]\n");
  printf("  rng_test all\n");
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
  if (strcmp(argv[1], "dump") == 0)
    {
      return cmd_dump(argc, argv);
    }
  if (strcmp(argv[1], "stats") == 0)
    {
      return cmd_stats(argc, argv);
    }
  if (strcmp(argv[1], "bench") == 0)
    {
      return cmd_bench(argc, argv);
    }
  if (strcmp(argv[1], "all") == 0)
    {
      return cmd_all();
    }

  print_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("rng_test: CONFIG_OS_RNG not enabled on this board.\n");
  return 1;
}

#endif
