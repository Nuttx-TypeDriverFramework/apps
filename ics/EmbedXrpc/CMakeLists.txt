# ##############################################################################
# apps/ics/EmbedXrpc/CMakeLists.txt
#
# SPDX-License-Identifier: Apache-2.0
#
# Licensed to the Apache Software Foundation (ASF) under one or more contributor
# license agreements.  See the NOTICE file distributed with this work for
# additional information regarding copyright ownership.  The ASF licenses this
# file to you under the Apache License, Version 2.0 (the "License"); you may not
# use this file except in compliance with the License.  You may obtain a copy of
# the License at
#
# http://www.apache.org/licenses/LICENSE-2.0
#
# Unless required by applicable law or agreed to in writing, software
# distributed under the License is distributed on an "AS IS" BASIS, WITHOUT
# WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.  See the
# License for the specific language governing permissions and limitations under
# the License.
#
# ##############################################################################

if(CONFIG_ICS_EMBEDXRPC)

  # Define ICS root directory
  get_filename_component(ICS_ROOT_DIR ${CMAKE_CURRENT_SOURCE_DIR}/.. ABSOLUTE)

  # Create EmbedXrpc static library
  nuttx_add_library(embedxrpc STATIC)

  # Add source files
  set(EMBEDXRPC_SRCS
    Runtime/Cpp/EmbedXrpcObject.cpp
    Runtime/Cpp/SoftCrc32.c
  )

  target_sources(embedxrpc PRIVATE ${EMBEDXRPC_SRCS})

  # Add include directories
  target_include_directories(embedxrpc PUBLIC
    ${CMAKE_CURRENT_SOURCE_DIR}/Runtime/Cpp
  )

  target_include_directories(embedxrpc PRIVATE
    ${ICS_ROOT_DIR}
  )

  # Link to apps library
  target_link_libraries(apps PRIVATE embedxrpc)

endif()

