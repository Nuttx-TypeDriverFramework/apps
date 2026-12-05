############################################################################
# apps/testing/typed_i2c_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_I2C_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_I2C_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_I2C_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_I2C_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_i2c_test_main.c

include $(APPDIR)/Application.mk
