############################################################################
# apps/testing/typed_mtd_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_MTD_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_MTD_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_MTD_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_MTD_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_mtd_test_main.c

include $(APPDIR)/Application.mk
