############################################################################
# apps/testing/typed_eth_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_ETH_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_ETH_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_ETH_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_ETH_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_eth_test_main.c

include $(APPDIR)/Application.mk
