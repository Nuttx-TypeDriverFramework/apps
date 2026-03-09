if(CONFIG_ICS_NATIVEAOT_PUBLISH)

    nuttx_add_library(nativeaot_loader STATIC)
    target_sources(nativeaot_loader PRIVATE
        ${CMAKE_CURRENT_LIST_DIR}/user_code/ics_app_main.cpp
        ${CMAKE_CURRENT_LIST_DIR}/user_code/usercode.cpp
    )

    #打印ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME
    message(STATUS "ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME: ${CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME}")

  #对全局nuttx target 增加链接选项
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
        )

    
    if(CONFIG_BUILD_PROTECTED)
        target_link_libraries(nuttx_user PRIVATE ${LD_FLAGS})
        set(PAL_LIB_DIR ${CMAKE_CURRENT_LIST_DIR}/aot_runtime/build_protected)
    else()
        target_link_libraries(nuttx PRIVATE ${LD_FLAGS})
        set(PAL_LIB_DIR ${CMAKE_CURRENT_LIST_DIR}/aot_runtime/build_flat)    
    endif()
    
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libllvm_libunwind.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libnativeaot.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libnativeaot_asm.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libopenssl.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libSystem_Native.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libSystem_Net_Security_Native_Nuttx.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libSystem_Security_Cryptography_Native.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libnuttx_sharp.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libSystem_IO_Compression_Native.a)
    nuttx_add_extra_library( ${PAL_LIB_DIR}/libBrotli.a)
    nuttx_add_extra_library(${CMAKE_CURRENT_LIST_DIR}/CSharpObjectFile/${CONFIG_ICS_NATIVEAOT_CSHARP_OBJECT_FILE_NAME})
endif()


if(CONFIG_DEV_NATIVEAOT)
include(${CMAKE_CURRENT_LIST_DIR}/../../../../coreclr/nativeaot/Runtime/Nuttx.cmake)

nuttx_add_library(nativeaot_loader STATIC)
target_sources(nativeaot_loader PRIVATE
    ${CMAKE_CURRENT_LIST_DIR}/../NativeAot/user_code/ics_app_main.cpp
    ${CMAKE_CURRENT_LIST_DIR}/../NativeAot/user_code/usercode.cpp
)

#对Board目标增加

endif()

