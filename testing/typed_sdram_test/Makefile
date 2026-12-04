############################################################################
# apps/testing/typed_sdram_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_SDRAM_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_SDRAM_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_SDRAM_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_SDRAM_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_sdram_test_main.c

include $(APPDIR)/Application.mk
