############################################################################
# apps/testing/typed_rng_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_RNG_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_RNG_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_RNG_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_RNG_TEST)

CFLAGS   += -Wall -Wextra -Werror -Wshadow -Wundef
MAINSRC   = typed_rng_test_main.c

include $(APPDIR)/Application.mk
