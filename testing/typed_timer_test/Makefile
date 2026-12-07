############################################################################
# apps/testing/typed_timer_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_TIMER_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_TIMER_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_TIMER_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_TIMER_TEST)

CFLAGS   += -Wall -Wextra -Wshadow -Wundef -Werror
MAINSRC   = typed_timer_test_main.c

include $(APPDIR)/Application.mk
