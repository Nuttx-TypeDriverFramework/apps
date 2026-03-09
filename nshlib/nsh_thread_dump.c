#include <nuttx/config.h>
#include <fcntl.h>
#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <sched.h>
#include "nsh.h"
#include "nsh_console.h"
int cmd_thread_dump(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    void* backtrace_buffer[64];

    long pid_num= atoi((const char *)argv[1]);
    int ret=sched_backtrace(pid_num,(void **)&backtrace_buffer,64,0);
    for(int i=0;i<ret;i++)
    {
        nsh_output(vtbl, "  0x%08x\n", (unsigned int)backtrace_buffer[i]);
    }
    nsh_output(vtbl, "\n");
    return 0;
}
