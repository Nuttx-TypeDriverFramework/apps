############################################################################
# apps/testing/typed_usb_test/Makefile
#
# SPDX-License-Identifier: Apache-2.0
############################################################################

include $(APPDIR)/Make.defs

PROGNAME  = $(CONFIG_TESTING_TYPED_USB_TEST_PROGNAME)
PRIORITY  = $(CONFIG_TESTING_TYPED_USB_TEST_PRIORITY)
STACKSIZE = $(CONFIG_TESTING_TYPED_USB_TEST_STACKSIZE)
MODULE    = $(CONFIG_TESTING_TYPED_USB_TEST)

CFLAGS   += -Wall -Wextra -Werror
MAINSRC   = typed_usb_test_main.c

include $(APPDIR)/Application.mk
