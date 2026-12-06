############################################################################
# apps/testing/typed_display_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_DISPLAY_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_DISPLAY_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_DISPLAY_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_DISPLAY_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_display_test_main.c

include $(APPDIR)/Application.mk
