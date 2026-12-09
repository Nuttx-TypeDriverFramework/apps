############################################################################
# apps/testing/typed_waitset_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_WAITSET_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_WAITSET_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_WAITSET_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_WAITSET_TEST)

CFLAGS   += -Wall -Wextra -Wshadow -Wundef -Werror
MAINSRC   = typed_waitset_test_main.c

include $(APPDIR)/Application.mk
