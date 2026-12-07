############################################################################
# apps/testing/typed_input_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_INPUT_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_INPUT_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_INPUT_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_INPUT_TEST)

CFLAGS   += -Wall -Wextra -Werror -Wshadow
MAINSRC   = typed_input_test_main.c

include $(APPDIR)/Application.mk
