# ##############################################################################
# apps/system/lsdev/CMakeLists.txt
# ##############################################################################

if(CONFIG_SYSTEM_LSDEV)
  nuttx_add_application(
    NAME ${CONFIG_SYSTEM_LSDEV_PROGNAME}
    SRCS lsdev_main.c
    STACKSIZE ${CONFIG_SYSTEM_LSDEV_STACKSIZE}
    PRIORITY ${CONFIG_SYSTEM_LSDEV_PRIORITY}
    COMPILE_FLAGS -Wall -Wextra -Werror -Wshadow)
endif()
