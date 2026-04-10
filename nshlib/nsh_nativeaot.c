#include <nuttx/config.h>
#include <fcntl.h>
#include <unistd.h>
#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <sched.h>
#include "nsh.h"
#include "nsh_console.h"

#define ACTIVE_CODE_DEVICE_PATH   "/dev/activeCodeArea"
#define ACTIVE_CODE_BINARY_LEN    32
#define ACTIVE_CODE_HEX_STR_LEN   (ACTIVE_CODE_BINARY_LEN * 2)

static int activecode_hex_nibble(char c)
{
    if (c >= '0' && c <= '9')
    {
        return (int)(c - '0');
    }

    if (c >= 'a' && c <= 'f')
    {
        return (int)(c - 'a' + 10);
    }

    if (c >= 'A' && c <= 'F')
    {
        return (int)(c - 'A' + 10);
    }

    return -1;
}

static int activecode_parse_ascii_hex(const char *input,
                                      unsigned char out[ACTIVE_CODE_BINARY_LEN])
{
    char clean[ACTIVE_CODE_HEX_STR_LEN + 1];
    int count = 0;

    for (; *input != '\0'; ++input)
    {
        int nibble = activecode_hex_nibble(*input);
        if (nibble >= 0)
        {
            if (count >= ACTIVE_CODE_HEX_STR_LEN)
            {
                return -1;
            }

            clean[count++] = *input;
        }
        else if (*input == ' ' || *input == ':' || *input == '-')
        {
            /* 允许分隔符 */
        }
        else
        {
            return -1;
        }
    }

    if (count != ACTIVE_CODE_HEX_STR_LEN)
    {
        return -1;
    }

    for (int i = 0; i < ACTIVE_CODE_BINARY_LEN; ++i)
    {
        int hi = activecode_hex_nibble(clean[i * 2]);
        int lo = activecode_hex_nibble(clean[i * 2 + 1]);
        if (hi < 0 || lo < 0)
        {
            return -1;
        }

        out[i] = (unsigned char)((hi << 4) | lo);
    }

    return 0;
}

#ifdef CONFIG_ICS_NATIVEAOT_NSH_SUPPORT
int nativeaot_main(int argc, char *argv[]);
int cmd_nativeaot(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    return nativeaot_main(argc, argv);
}
#endif

int cmd_write_activecode(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    unsigned char active_code[ACTIVE_CODE_BINARY_LEN];
    int fd;
    int ret = ERROR;

    if (argc != 2)
    {
        nsh_output(vtbl, "Usage: %s <active_code_hex_64chars>\n", argv[0]);
        return ERROR;
    }

    if (activecode_parse_ascii_hex(argv[1], active_code) != 0)
    {
        nsh_output(vtbl,
                   "%s: invalid active code format, expected 32-byte ASCII hex (64 chars)\n",
                   argv[0]);
        return ERROR;
    }

    fd = open(ACTIVE_CODE_DEVICE_PATH, O_WRONLY);
    if (fd < 0)
    {
        nsh_error(vtbl, g_fmtcmdfailed, argv[0], "open", NSH_ERRNO);
        return ERROR;
    }

    if (write(fd, active_code, ACTIVE_CODE_BINARY_LEN) != ACTIVE_CODE_BINARY_LEN)
    {
        nsh_error(vtbl, g_fmtcmdfailed, argv[0], "write", NSH_ERRNO);
        goto write_out;
    }

    nsh_output(vtbl, "active code written to %s (%d bytes)\n",
               ACTIVE_CODE_DEVICE_PATH, ACTIVE_CODE_BINARY_LEN);
    ret = OK;

write_out:
    close(fd);
    return ret;
}

int cmd_read_activecode(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    unsigned char active_code[ACTIVE_CODE_BINARY_LEN];
    int fd;
    int ret = ERROR;

    if (argc != 1)
    {
        nsh_output(vtbl, "Usage: %s\n", argv[0]);
        return ERROR;
    }

    fd = open(ACTIVE_CODE_DEVICE_PATH, O_RDONLY);
    if (fd < 0)
    {
        nsh_error(vtbl, g_fmtcmdfailed, argv[0], "open", NSH_ERRNO);
        return ERROR;
    }

    if (read(fd, active_code, ACTIVE_CODE_BINARY_LEN) != ACTIVE_CODE_BINARY_LEN)
    {
        nsh_error(vtbl, g_fmtcmdfailed, argv[0], "read", NSH_ERRNO);
        goto read_out;
    }

    nsh_output(vtbl, "active code read from %s:\n", ACTIVE_CODE_DEVICE_PATH);
    for (int i = 0; i < ACTIVE_CODE_BINARY_LEN; ++i)
    {
        nsh_output(vtbl, "%02x", active_code[i]);
    }
    nsh_output(vtbl, "\n");
    ret = OK;
read_out:
    close(fd);
    return ret;
}