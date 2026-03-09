#include <nuttx/config.h>
#ifdef CONFIG_ICS_NATIVEAOT_NSH_SUPPORT
#include <fcntl.h>
#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <sched.h>
#include "nsh.h"
#include "nsh_console.h"
 int nativeaot_main(int argc, char *argv[]);
int cmd_nativeaot(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    return nativeaot_main(argc, argv);
}

#endif
