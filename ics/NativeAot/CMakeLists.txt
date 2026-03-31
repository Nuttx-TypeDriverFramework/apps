
if(CONFIG_ICS_NATIVEAOT_PUBLISH OR CONFIG_ICS_NATIVEAOT_DEV)

    nuttx_add_library(nativeaot_loader STATIC)
    target_sources(nativeaot_loader PRIVATE
        ${CMAKE_CURRENT_LIST_DIR}/user_code/ics_app_main.cpp
        ${CMAKE_CURRENT_LIST_DIR}/user_code/usercode.cpp
    )


    if (CONFIG_NATIVEAOT_LINKER_MULTIPLE_ENABLE)
        set(PROJECT_ALL_LIBS_DIR ${NUTTX_APPS_DIR}/ics/NativeAot/libs/build_flat_multiple_link)
    else()
        set(PROJECT_ALL_LIBS_DIR ${NUTTX_APPS_DIR}/ics/NativeAot/libs/build_flat)
    endif()

    set(AOT_RUNTIME_DIR ${PROJECT_ALL_LIBS_DIR}/aot_runtime)
    set(ICS_NATIVEAOT_USER_LIBS_DIR ${PROJECT_ALL_LIBS_DIR}/sdk)

    #因为使用了llvm libunwind，根据原版nativeaot的做法，是需要编译Unwind-EHABI.cpp的
    #但是如果编译了Unwind-EHABI.cpp，会导致链接时出现重复定义错误，比如_Unwind_RaiseException
    #而_Unwind_RaiseException这些数据在libgcc.a中已经有定义了
    #所以使用了-Wl,--wrap=这样的链接选项，让链接器把对这些符号的引用都重定向到__wrap_前缀的符号上
    #然后我们自己实现这些__wrap_前缀的符号(在libunwind_jmp.s中)，调用llvm libunwind的实现
    #这样就避免了重复定义的问题，同时也能使用llvm libunwind的功能

    set(LD_FLAGS
        -Wl,--wrap=_Unwind_RaiseException
        -Wl,--wrap=_Unwind_Resume
        -Wl,--wrap=_Unwind_ForcedUnwind
        -Wl,--wrap=_Unwind_Complete
        -Wl,--wrap=_Unwind_DeleteException
        -Wl,--wrap=_Unwind_GetRegionStart
        -Wl,--wrap=_Unwind_GetLanguageSpecificData
        -Wl,--wrap=_Unwind_VRS_Get
        -Wl,--wrap=_Unwind_VRS_Set
        -Wl,--wrap=_Unwind_VRS_Pop
        -Wl,--wrap=__gnu_unwind_frame
        -Wl,--wrap=__aeabi_unwind_cpp_pr0
        -Wl,--wrap=__aeabi_unwind_cpp_pr1
        -Wl,--wrap=__aeabi_unwind_cpp_pr2
        )
        # 如果不是一次成型 就要链接上ilc生成的obj文件
    if (NOT CONFIG_NATIVEAOT_LINKER_MULTIPLE_ENABLE)
        #打印CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME
        message(STATUS "CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME: ${CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME}")
        list(APPEND LD_FLAGS ${CMAKE_CURRENT_LIST_DIR}/CSharpObjectFile/${CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME})
    endif()


    if (CONFIG_NATIVEAOT_LINKER_MULTIPLE_ENABLE)

        # 可选：仅在 multiple-link 场景，从外部文件加载需要强制保留的符号，便于后续只改一个文件。
        # 1) CMake 文件：定义变量 ICS_NATIVEAOT_UNDEFINED_SYMBOLS（元素形如 -Wl,--undefined=xxx）
        # 2) TXT 文件：每行一个符号名（支持空行和 # 注释行）
        set(ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE
            "${CMAKE_CURRENT_LIST_DIR}/makesdk/undefined_symbols.cmake"
            CACHE FILEPATH
            "Path to undefined symbols file (.cmake or .txt) for Stage-1 link keepalive"
            FORCE)

        if(ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE AND EXISTS "${ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE}")
            get_filename_component(_undef_ext "${ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE}" EXT)
            string(TOLOWER "${_undef_ext}" _undef_ext_lower)

            if(_undef_ext_lower STREQUAL ".cmake")
                unset(ICS_NATIVEAOT_UNDEFINED_SYMBOLS)
                include("${ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE}")
                if(DEFINED ICS_NATIVEAOT_UNDEFINED_SYMBOLS AND ICS_NATIVEAOT_UNDEFINED_SYMBOLS)
                    list(APPEND LD_FLAGS ${ICS_NATIVEAOT_UNDEFINED_SYMBOLS})
                endif()
            else()
                file(STRINGS "${ICS_NATIVEAOT_UNDEFINED_SYMBOLS_FILE}" _undef_symbols_raw)
                foreach(_sym IN LISTS _undef_symbols_raw)
                    string(STRIP "${_sym}" _sym_trim)
                    if(_sym_trim STREQUAL "")
                        continue()
                    endif()
                    if(_sym_trim MATCHES "^#")
                        continue()
                    endif()
                    list(APPEND LD_FLAGS "-Wl,--undefined=${_sym_trim}")
                endforeach()
            endif()
        endif()


        

        # 第二阶段 PAL 库 —— 在 Stage 1 上下文中编译，nuttx_post 完成后一并复制到 sdk/。
        # 链接步骤由独立的 sdk/CMakeLists.txt 负责，此处不执行链接。
        add_custom_target(
            copy_ics_nativeaot_nuttx_libs
            DEPENDS hal embedxrpc ics_csharp_pinvoke apps
            COMMAND ${CMAKE_COMMAND} -E copy $<TARGET_FILE:hal>                                 ${ICS_NATIVEAOT_USER_LIBS_DIR}/libhal.a
            COMMAND ${CMAKE_COMMAND} -E copy $<TARGET_FILE:embedxrpc>                           ${ICS_NATIVEAOT_USER_LIBS_DIR}/libembedxrpc.a
            COMMAND ${CMAKE_COMMAND} -E copy $<TARGET_FILE:ics_csharp_pinvoke>                  ${ICS_NATIVEAOT_USER_LIBS_DIR}/libics_csharp_pinvoke.a
            COMMAND ${CMAKE_COMMAND} -E copy $<TARGET_FILE:apps>                                ${ICS_NATIVEAOT_USER_LIBS_DIR}/libapps.a
        )
        add_dependencies(nuttx_post copy_ics_nativeaot_nuttx_libs)

        # 第一阶段完成后（nuttx.elf 已链接）自动生成第二阶段用户链接脚本及 C 桩文件
        set(ICS_NATIVEAOT_USER_IMAGE_ALIGN 1024)
        #定义ics_nativeaot_user构建cmake的文件名
        set(ICS_NATIVEAOT_USER_CMAKE_TEMPLATE CMakeLists.txt.ics_nativeaot_user.cmake)

        add_custom_target(gen_ics_user_ld

            COMMAND ${CMAKE_COMMAND} -E make_directory ${ICS_NATIVEAOT_USER_LIBS_DIR}

            COMMAND python
                ${CMAKE_CURRENT_LIST_DIR}/makesdk/gen_ics_nativeaot_user_libs_cmake.py
                --build-dir ${CMAKE_BINARY_DIR}
                --ics-nativeaot-user-libs-dir ${ICS_NATIVEAOT_USER_LIBS_DIR}
                --nuttx-dir ${NUTTX_DIR}
                --apps-dir ${NUTTX_APPS_DIR}
                --output ${ICS_NATIVEAOT_USER_LIBS_DIR}/${ICS_NATIVEAOT_USER_CMAKE_TEMPLATE}

            COMMAND python
                ${CMAKE_CURRENT_LIST_DIR}/makesdk/gen_user_link_script.py
                --nuttx-elf  ${CMAKE_BINARY_DIR}/nuttx.elf
                --align      ${ICS_NATIVEAOT_USER_IMAGE_ALIGN}
                --output     ${ICS_NATIVEAOT_USER_LIBS_DIR}/ics_user.ld
                --symbols-output ${ICS_NATIVEAOT_USER_LIBS_DIR}/nuttx_symbols.ld
                --header-c-output ${ICS_NATIVEAOT_USER_LIBS_DIR}/IcsUserAotImageHeader.c

            COMMAND ${CMAKE_COMMAND} -E copy
                ${CMAKE_CURRENT_LIST_DIR}/makesdk/post_link_crc.py
                ${ICS_NATIVEAOT_USER_LIBS_DIR}/post_link_crc.py

            DEPENDS nuttx
            COMMENT "Generating ICS NativeAOT user linker script: ics_user.ld"
            VERBATIM
        )
        add_dependencies(nuttx_post gen_ics_user_ld)

    endif()

    target_link_libraries(nuttx PRIVATE ${LD_FLAGS})

endif()



if(CONFIG_ICS_NATIVEAOT_PUBLISH)
    nuttx_add_extra_library( ${AOT_RUNTIME_DIR}/libllvm_libunwind.a)
    nuttx_add_extra_library( ${AOT_RUNTIME_DIR}/libnativeaot.a)
    nuttx_add_extra_library( ${AOT_RUNTIME_DIR}/libnativeaot_asm.a)

    if(NOT CONFIG_NATIVEAOT_LINKER_MULTIPLE_ENABLE) #如果没有使能多次链接，则直接把用户库也加到nuttx的链接里
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libopenssl.a)
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libSystem_Native.a)
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libSystem_Net_Security_Native_Nuttx.a)
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libSystem_Security_Cryptography_Native.a)
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libSystem_IO_Compression_Native.a)
        nuttx_add_extra_library( ${ICS_NATIVEAOT_USER_LIBS_DIR}/libBrotli.a)
    endif()

elseif(CONFIG_ICS_NATIVEAOT_DEV)
    include(${CMAKE_CURRENT_LIST_DIR}/../../../../coreclr/nativeaot/Runtime/Nuttx.cmake)
endif()

