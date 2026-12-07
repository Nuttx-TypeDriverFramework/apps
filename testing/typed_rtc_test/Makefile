############################################################################
# apps/testing/typed_rtc_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_RTC_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_RTC_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_RTC_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_RTC_TEST)

CFLAGS   += -Wall -Wextra -Werror -Wshadow
MAINSRC   = typed_rtc_test_main.c

include $(APPDIR)/Application.mk
