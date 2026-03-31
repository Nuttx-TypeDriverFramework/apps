#include "nshlib/nshlib.h"
#include "netutils/netlib.h"
#include "stdbool.h"
#include <errno.h>
#include <nuttx/config.h>
#include <sched.h>
#include <stdio.h>
#include <sys/boardctl.h>
#include <pthread.h>
#include <unistd.h>
#include <syslog.h>
#include <ics/nativeaot.h>
#include <fcntl.h>
#include <sys/stat.h>
#include <string.h>
#include <nuttx/usb/usbdev.h>
#include <nuttx/usb/composite.h>
#include <nuttx/usb/cdcacm.h>
int user_init(int argc, char *argv[]);

#define ICS_NATIVEAOT_GC_SEGMENT_ALIGN_BYTES (1024 * 1024)
#define GPIO_JMP_PIN_PATH "/dev/gpio_jmp_app"
#define ICS_NATIVEAOT_USER_IMAGE_PATH "/mnt/sd0/ics/ics_nativeaot_user_PostBuild.bin"

// 后续增加环境变量支持
//[    0.980000] SystemNative_GetEnv: DOTNET_SYSTEM_BUFFERS_SHAREDARRAYPOOL_MAXPARTITIONCOUNT
//[    0.980000] SystemNative_GetEnv: DOTNET_SYSTEM_BUFFERS_SHAREDARRAYPOOL_MAXARRAYSPERPARTITION
//[    0.710000] SystemNative_GetEnv: DOTNET_SYSTEM_IO_DISABLEFILELOCKING
NativeAotProcessEnvironment g_envs[] = {
    {"DOTNET_HeapVerify", "0"},
    {
        "DOTNET_GCRegionSize",
        "200000",
    },
    {"DOTNET_GCRegionRange", "1400000"},
    {"DOTNET_GCTotalPhysicalMemory", "1800000"},
    {"DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", "1"},
    {"DOTNET_Trace", "0"},
    {"DOTNET_FOH_SEGMENT_DEFAULT_SIZE", "1048576"}, // 1MB
#if defined(CONFIG_NATIVEAOT_LINKER_MULTIPLE_ENABLE)
    {"ICS_NATIVEAOT_USER_IMAGE_PATH", ICS_NATIVEAOT_USER_IMAGE_PATH},
#endif

};

// 检查GPIO引脚状态
bool check_gpio_pin_state(void)
{
    int fd = open(GPIO_JMP_PIN_PATH, O_RDONLY);
    if (fd < 0)
    {
        syslog(LOG_INFO, "read %s failed!\n", GPIO_JMP_PIN_PATH);
        return false;
    }

    int pin_state = 1;
    read(fd, &pin_state, 4);
    close(fd);

    return (pin_state == '1');
}

// 初始化USB设备作为U盘
bool initialize_usb_device(void)
{
    struct boardioc_usbdev_ctrl_s ctrl;
    void *handle = NULL;

    ctrl.usbdev = BOARDIOC_USBDEV_COMPOSITE;
    ctrl.action = BOARDIOC_USBDEV_INITIALIZE;
    ctrl.instance = 0;
    ctrl.config = 0;
    ctrl.handle = NULL;

    int ret = boardctl(BOARDIOC_USBDEV_CONTROL, (uintptr_t)&ctrl);
    if (ret != 0)
    {
        syslog(LOG_INFO, "initialize USB device failed: %d\n", ret);
        return false;
    }

    ctrl.usbdev = BOARDIOC_USBDEV_COMPOSITE;
    ctrl.action = BOARDIOC_USBDEV_CONNECT;
    ctrl.instance = 0;
    ctrl.config = 0;
    ctrl.handle = &handle;

    ret = boardctl(BOARDIOC_USBDEV_CONTROL, (uintptr_t)&ctrl);
    if (ret != 0)
    {
        syslog(LOG_INFO, "connect USB device failed: %d\n", ret);
        return false;
    }

    syslog(LOG_INFO, "USB device initialized as storage device\n");
    return true;
}

extern "C" int ics_app_main(int argc, char *argv[])
{
    boardctl(BOARDIOC_INIT, 0);
    struct sched_param param;
#if 0
    sched_getparam(0, &param);
    if (param.sched_priority != CONFIG_SYSTEM_NSH_PRIORITY)
     {
       /* If not then set the priority to the configured priority */
 
       param.sched_priority = CONFIG_SYSTEM_NSH_PRIORITY;
       sched_setscheduler(0, SCHED_RR, &param);
     }
#endif
    /* Initialize the NSH library */
    nsh_initialize();
    // 这里可以添加更多的用户代码
    user_init(argc, argv);

    // 从ics_boot.c集成的逻辑：检查GPIO引脚
    bool pin_valid = check_gpio_pin_state();
    if (pin_valid)
    {
#ifndef CONFIG_ICS_NATIVEAOT_NSH_SUPPORT
        // 必须在 nativeaot_main 之前设置
        bool gc_align_ok = ics_nativeaot_gc_set_segment_align(ICS_NATIVEAOT_GC_SEGMENT_ALIGN_BYTES);
        if (!gc_align_ok)
        {
            syslog(LOG_INFO, "ics_nativeaot_gc_set_segment_align failed, align=%u\n", (unsigned)ICS_NATIVEAOT_GC_SEGMENT_ALIGN_BYTES);
        }
        ics_nativeaot_set_environment(g_envs, sizeof(g_envs) / sizeof(g_envs[0]));
        nativeaot_main(argc, argv);
#endif
    }
    else
    {
        syslog(LOG_INFO, "GPIO pin is not valid, skipping user image load\n");
    }

    /* Start the NSH shell */
    return nsh_consolemain(0, NULL);
}
extern "C"
{
    static char build_info[256];
#include <sys/utsname.h>
    const char *GetIcsBuildString()
    {
        // 这里可以返回一些构建相关的信息，比如版本号、构建时间等
        // nuttx version + build time
        struct utsname buf;
        uname(&buf);
        // 将 sysname  nodename release version machine 拼接成一个字符串返回
        snprintf(build_info, sizeof(build_info), "%s %s %s %s %s build time: %s", buf.sysname, buf.nodename, buf.release,
                 buf.version, buf.machine, __TIME__);
        return build_info;
    }
}
