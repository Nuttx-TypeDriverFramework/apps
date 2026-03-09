/*
internal static class NativeMethods
{
    //查询can device索引是否存在
    [DllImport("*")]
    internal static extern bool Hal_CanX_IsDeviceIndexValid(int deviceIndex);

    //设置全局CAN设备的接收事件句柄
    [DllImport("*")]
    internal static extern void Hal_CanX_SetGlobalEventHandle(IntPtr eventHandle);

    [DllImport("*")]
    internal static extern bool Hal_CanX_Open(int deviceIndex, ref CanXConfig config);
    [DllImport("*")]
    internal static extern void Hal_CanX_Close(int deviceIndex);
    [DllImport("*")]
    internal static extern bool Hal_CanX_SendPacket(int deviceIndex, ref CanXPacket packet, uint timeoutMs);


    public const int MaxCanDataLen = 64; // 根据实际 native 最大数据长度调整

    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal unsafe struct CanXPacketNative
    {
        public UInt32 Identifier;
        public byte DataLen;
        // 使其成为 blittable fixed buffer
        public fixed byte Data[MaxCanDataLen];
        public UInt32 Flags;
        public UInt64 Key;
        public UInt32 UserData;
    }

    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal struct CanXSentResultNative
    {
        public UInt64 Key;
        public UInt32 ErrorCode;
    }


    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal struct CanXRateNative
    {
        public UInt32 Rate;
        public UInt32 Prescaler;
        public UInt32 Sjw;
        public UInt32 Ts1;
        public UInt32 Ts2;
    }
    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal struct CanXConfigNative
    {
        public CanXFrameFormat FrameFormat;
        public byte IsEnableFilter;
        public byte IsEnableChannel;
        public CanXRunMode RunMode;
        public CanXRateNative BaudRateConfig;
        public UInt32 FrameId;
        public UInt32 FrameIdMask;
        public CanFdMode FdMode;
        public CanXRateNative DataRateConfig;
    }

    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal struct CanXBusStateNative
    {
        public CanXBusStateType State;
        public UInt32 TxErrorCounter;
        public UInt32 RxErrorCounter;
        public UInt32 SentCounter;
        public UInt32 ReceivedCounter;
        public UInt64 TxTimeNs;
        public UInt64 RxTimeNs;
        public UInt32 BusLoad;
    }
    [StructLayout(LayoutKind.Sequential,Pack =4)]
    internal struct CanXRxErrorEventNative
    {

        public CanXPacketFlags Flags;
        public UInt32 ErrorCode;
    }

    // EventNative 保持 Explicit 布局，payload 从 offset 16 开始
    [StructLayout(LayoutKind.Explicit)]
    internal unsafe struct EventNative
    {
        [FieldOffset(0)] public CanXEventType EventType;
        [FieldOffset(4)] public UInt64 TimeStamp;
        [FieldOffset(12)] public UInt32 ChannelIndex;
        // payload union at offset 16
        [FieldOffset(16)] public CanXPacketNative CanXRxPacket;
        [FieldOffset(16)] public CanXSentResultNative CanXSentResult;
        [FieldOffset(16)] public CanXBusStateNative CanXBusState;
        [FieldOffset(16)] public CanXRxErrorEventNative CanXRxErrorEvent;
    }
}
*/

#include <stdint.h>
#include <stdbool.h>
#include <string.h>
#include <ics/EmbedLibrary.h>
#include <ics/can.h>
// 函数实现
__attribute__((weak))
bool Hal_CanX_IsDeviceIndexValid(int32_t deviceIndex)
{
    return false;
}

__attribute__((weak))
bool Hal_CanX_SetGlobalEventHandle(QueueHandle_t eventHandle,int itemSize)
{
    return false;
}

// 打开CAN设备
__attribute__((weak))
bool Hal_CanX_Open(int32_t deviceIndex, CanXConfigNative* config)
{
    
    return false;
}

// 关闭CAN设备
__attribute__((weak))
void Hal_CanX_Close(int32_t deviceIndex)
{

}

// 发送CAN数据包
//弱符号
__attribute__((weak))
void Hal_CanX_SendPacket(int32_t deviceIndex, CanXPacketNative* packet)
{

}