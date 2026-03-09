#include <nuttx/config.h>
#ifdef CONFIG_MONO_VM
#include "nsh.h"
#include <fcntl.h>
#include <stdlib.h>
#include <stdio.h>
#include <string.h>
int cmd_mono_auto_run(FAR struct nsh_vtbl_s *vtbl, int argc, char **argv)
{
    int fd=open(CONFIG_MONO_IS_AUTO_RUN_FILE_NAME,O_WRONLY|O_CREAT);
    if(fd<0)
    {
        return -1;
    }
    write(fd,argv[1],strlen(argv[1])+1);
    close(fd);
    return 0;
}
#endif