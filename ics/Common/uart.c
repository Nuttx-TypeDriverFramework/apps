/*
C# P/Invoke接口参考:

internal static class NativeMethods
{
    // 查询UART设备索引是否存在
    [DllImport("*")]
    internal static extern bool Hal_Uart_IsDeviceIndexValid(int uartIndex);

    // 设置全局的UART事件队列句柄（所有UART设备共享）
    [DllImport("*")]
    internal static extern bool Hal_Uart_SetGlobalEventHandle(IntPtr eventHandle);

    // 打开UART设备
    [DllImport("*")]
    internal static extern bool Hal_Uart_Open(int uartIndex, ref UartConfigNative config);

    // 关闭UART设备
    [DllImport("*")]
    internal static extern void Hal_Uart_Close(int uartIndex);

    // 同步发送UART数据
    [DllImport("*")]
    internal static extern bool Hal_Uart_Send(int uartIndex, IntPtr buffer, uint length, 
                                               uint timeoutMs);

    // 启动UART接收
    [DllImport("*")]
    internal static extern bool Hal_Uart_StartReceive(int uartIndex);

    // UART事件类型
    internal enum UartEventType : uint
    {
        RxData = 0,        // 接收数据事件
        Error = 1,         // 错误事件
        Overflow = 2,      // 溢出事件
        QuitEvent = 255    // 退出事件
    }

    // UART数据位
    internal enum UartDataBits
    {
        DataBits7 = 7,
        DataBits8 = 8,
        DataBits9 = 9
    }

    // UART停止位
    internal enum UartStopBits
    {
        StopBits1 = 0,
        StopBits1_5 = 1,
        StopBits2 = 2
    }

    // UART校验位
    internal enum UartParity
    {
        None = 0,
        Odd = 1,
        Even = 2
    }

    // UART流控
    internal enum UartFlowControl
    {
        None = 0,
        RtsCts = 1,
        XonXoff = 2
    }

    // UART配置结构
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct UartConfigNative
    {
        public UInt32 BaudRate;              // 波特率
        public UartDataBits DataBits;        // 数据位
        public UartStopBits StopBits;        // 停止位
        public UartParity Parity;            // 校验位
        public UartFlowControl FlowControl;  // 流控
        public IntPtr RxBuffer;              // 接收缓冲区指针
        public UInt32 RxBufferSize;          // 接收缓冲区大小
    }

    // UART接收数据结构
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct UartRxDataNative
    {
        public UInt32 Length;        // 接收到的数据长度
    }

    // UART错误事件结构
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct UartErrorEventNative
    {
        public UInt32 ErrorCode;     // 错误码
    }

    // UART溢出事件结构
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct UartOverflowEventNative
    {
        public UInt32 LostBytes;     // 丢失的字节数
    }

    // UART事件结构（Explicit布局）
    [StructLayout(LayoutKind.Explicit)]
    internal struct UartEventNative
    {
        [FieldOffset(0)] public UartEventType EventType;
        [FieldOffset(4)] public UInt64 TimeStamp;
        [FieldOffset(12)] public UInt32 UartIndex;
        // payload union at offset 16
        [FieldOffset(16)] public UartRxDataNative RxData;
        [FieldOffset(16)] public UartErrorEventNative ErrorEvent;
        [FieldOffset(16)] public UartOverflowEventNative OverflowEvent;
    }
}
*/

#include <stdint.h>
#include <stdbool.h>
#include <string.h>
#include <ics/EmbedLibrary.h>
#include <ics/uart.h>

// ============================================================================
// 弱符号函数实现
// ============================================================================

/**
 * @brief 查询UART设备索引是否存在
 */
__attribute__((weak))
bool Hal_Uart_IsDeviceIndexValid(int32_t uartIndex)
{
    // 默认实现返回false，实际项目中需要在具体平台实现
    return false;
}

/**
 * @brief 设置全局的UART事件队列句柄（所有UART设备共享）
 */
__attribute__((weak))
bool Hal_Uart_SetGlobalEventHandle(El_Queue_t eventHandle)
{
    // 默认实现返回false，实际项目中需要在具体平台实现
    // 此函数应该：
    // 1. 保存事件队列句柄，用于所有UART设备发送事件（接收、溢出、错误等）
    return false;
}

/**
 * @brief 打开UART设备
 */
__attribute__((weak))
bool Hal_Uart_Open(int32_t uartIndex, UartConfigNative* config)
{
    // 默认实现返回false，实际项目中需要在具体平台实现
    // 此函数应该：
    // 1. 初始化UART硬件
    // 2. 根据config配置波特率、数据位、停止位、校验位、流控等参数
    // 3. 启动接收任务或中断
    return false;
}

/**
 * @brief 关闭UART设备
 */
__attribute__((weak))
void Hal_Uart_Close(int32_t uartIndex)
{
    // 默认实现为空，实际项目中需要在具体平台实现
    // 此函数应该：
    // 1. 停止UART接收和发送
    // 2. 关闭UART硬件
    // 3. 释放相关资源
}

/**
 * @brief 同步发送UART数据
 */
__attribute__((weak))
bool Hal_Uart_Send(int32_t uartIndex, const uint8_t* buffer, uint32_t length, 
                    uint32_t timeoutMs)
{
    // 默认实现返回false，实际项目中需要在具体平台实现
    // 此函数应该：
    // 1. 同步发送数据，阻塞等待发送完成或超时
    // 2. 如果发送成功返回true，失败返回false
    // 3. 支持超时机制
    return false;
}

/**
 * @brief 启动UART接收
 */
__attribute__((weak))
bool Hal_Uart_StartReceive(int32_t uartIndex)
{
    // 默认实现返回false，实际项目中需要在具体平台实现
    // 此函数应该：
    // 1. 重新启DMA接收
    // 2. 成功返回true，失败返回false
    return false;
}
