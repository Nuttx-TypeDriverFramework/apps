############################################################################
# apps/testing/typed_crc_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_CRC_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_CRC_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_CRC_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_CRC_TEST)

CFLAGS   += -Wall -Wextra -Werror -Wshadow -Wundef
MAINSRC   = typed_crc_test_main.c

include $(APPDIR)/Application.mk
