############################################################################
# apps/testing/typed_jpeg_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_JPEG_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_JPEG_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_JPEG_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_JPEG_TEST)

CFLAGS   += -Wall -Wextra -Werror -Wshadow -Wundef
MAINSRC   = typed_jpeg_test_main.c

include $(APPDIR)/Application.mk
