############################################################################
# apps/testing/typed_dtb_tool/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_DTB_TOOL_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_DTB_TOOL_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_DTB_TOOL_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_DTB_TOOL)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_dtb_tool_main.c

include $(APPDIR)/Application.mk
