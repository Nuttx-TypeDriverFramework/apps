#include <nuttx/config.h>
#include <errno.h>
#include <sched.h>
#include <stdint.h>
#include <stdio.h>
#include <sys/boardctl.h>
#include <sys/stat.h>
#include <unistd.h>
#include <pthread.h>
#include "nshlib/nshlib.h"
#include <nuttx/usb/usbdev.h>
#include <nuttx/usb/composite.h>
#include <nuttx/usb/cdcacm.h>
#include <fcntl.h>
#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <syslog.h>
#define ICS_APP_PATH "/mnt/sd0/ics/nuttx.bin"
extern int APP_IMAGE_START;
#define ICS_APP_ENTRY_ADDRESS (((uint32_t)&APP_IMAGE_START) +0x1000) //这4K是app的固件header,开源版本的固件不打包,但是为了和商业版本的固件兼容,这里保留了这个header的空间
bool read_app(void)
{

    struct stat file_stat;
    if (stat(ICS_APP_PATH, &file_stat) != 0) {
        syslog(LOG_INFO,"get %s faield!\n",ICS_APP_PATH);
        return false;
    }

    int fd=open(ICS_APP_PATH,O_RDONLY);
    if(fd<0)
    {
        syslog(LOG_INFO,"open %s failed!\n",ICS_APP_PATH);
        return false;
    }
    
    read(fd,(void *)ICS_APP_ENTRY_ADDRESS,file_stat.st_size);
    close(fd);
    return true;
}
void board_jmp2app(void *address);
#define SDRAM_SIZE  64*1024*1024
int ics_app_main(int argc, FAR char *argv[])
{
    struct sched_param param;
    int ret = 0;
#if 0
    //test sdram
    memset(ICS_APP_ENTRY_ADDRESS,0x3C,SDRAM_SIZE);
    ret=memcmp(ICS_APP_ENTRY_ADDRESS,ICS_APP_ENTRY_ADDRESS+SDRAM_SIZE/2,SDRAM_SIZE/2);
    if(ret!=0)
    {
        syslog(LOG_INFO,"test sdram failed\n");
        return -1;
    }
    
#endif
   
    boardctl(BOARDIOC_INIT, 0);
    nsh_initialize();
    char *jmp_pin_path="/dev/gpio_jmp_app";
    int fd=open(jmp_pin_path,O_RDONLY);
    if(fd<0)
    {
        syslog(LOG_INFO,"read %s failed!\n",jmp_pin_path);
        return -1;
    }
    int pin_state=1;
    read(fd,&pin_state,4);
    close(fd);
    if(pin_state=='1')
    {
        bool read_flag=read_app();
        if(read_flag)
        {
            //todo:check app
            //这里直接调用硬件平台的函数，因为boardctl(BOARDIOC_BOOT_IMAGE, (uintptr_t)&info); 并不符合我的需求，要不然我直接用它的BOOT算了
            //这里直接调用void board_jmp2app(void *address);
            ret=nx_umount2("/mnt/sd0",0);
            syslog(LOG_INFO,"starting kernel...\n");
            board_jmp2app((void*)ICS_APP_ENTRY_ADDRESS);
        }
    }
    
    struct boardioc_usbdev_ctrl_s ctrl;
    void *handle=NULL;
    ctrl.usbdev   = BOARDIOC_USBDEV_COMPOSITE;
    ctrl.action   = BOARDIOC_USBDEV_INITIALIZE;
    ctrl.instance = 0;
    ctrl.config   = 0;
    ctrl.handle   = NULL;
    ret = boardctl(BOARDIOC_USBDEV_CONTROL, (uintptr_t)&ctrl);
    
    ctrl.usbdev   = BOARDIOC_USBDEV_COMPOSITE;
    ctrl.action   = BOARDIOC_USBDEV_CONNECT;
    ctrl.instance = 0;
    ctrl.config   = 0;
    ctrl.handle   = &handle;
    ret = boardctl(BOARDIOC_USBDEV_CONTROL, (uintptr_t)&ctrl);
    
    sched_getparam(0, &param);
   if (param.sched_priority != CONFIG_SYSTEM_NSH_PRIORITY)
     {
       /* If not then set the priority to the configured priority */
 
       param.sched_priority = CONFIG_SYSTEM_NSH_PRIORITY;
       sched_setparam(0, &param);
     }
 
   /* Initialize the NSH library */
     
   
   ret = nsh_consolemain(argc, argv);
 
   /* nsh_consolemain() should not return.  So if we get here, something
    * is wrong.
    */
 
   syslog(LOG_INFO,"ERROR: nsh_consolemain() returned: %d\n", ret);
   ret = 1;
    return ret;
}
