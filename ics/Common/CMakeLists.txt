if(CONFIG_ICS_CSHARP)
    nuttx_add_library(ics_csharp_pinvoke STATIC)
    target_sources(ics_csharp_pinvoke PRIVATE
        ${CMAKE_CURRENT_LIST_DIR}/can.c
        ${CMAKE_CURRENT_LIST_DIR}/net.c
        ${CMAKE_CURRENT_LIST_DIR}/uart.c
        ${CMAKE_CURRENT_LIST_DIR}/EmbedLibrary/queue_noos_and_win32.c
        ${CMAKE_CURRENT_LIST_DIR}/EmbedLibrary/stream_buffer_noos_and_win32.c
        ${CMAKE_CURRENT_LIST_DIR}/EmbedLibrary/Posix.Port/El.Posix.Port.cpp
    )
endif()