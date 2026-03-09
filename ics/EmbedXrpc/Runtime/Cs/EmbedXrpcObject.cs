using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using David.Common;
namespace EmbedXrpc
{

    public class EmbedXrpcObject   
    {
        public UInt32 TimeOut { get; set; }
        public SemaphoreSlim ObjectMutex { get; private set; } = new SemaphoreSlim(1, 1);

        public Win32Queue<EmbeXrpcRawData> MessageQueueOfRequestServiceHandle { get; private set; } = new Win32Queue<EmbeXrpcRawData>();
        private List<ServiceDescribe> AllServices { get; set; } = new List<ServiceDescribe>();

        public Send Send;
        private Assembly Assembly;

        //server
        private Timer SuspendTimer;
        public void Start_SuspendTimer(int period)
        {
            SuspendTimer.Change(period, period);
        }
        public void Stop_SuspendTimer()
        {
            SuspendTimer.Change(Timeout.Infinite, Timeout.Infinite);
        }

        private Thread ServiceThreadHandle;
        private CancellationTokenSource ServiceThreadCancellationTokenSource;
        private Win32Queue<EmbeXrpcRawData> ServiceQueueHandle = new Win32Queue<EmbeXrpcRawData>();
        
        //public bool IsEnableMataDataEncode { get; set; }
        public int BufferLen { get; private set; }
        public byte[] RequestBuffer { get; private set; }
        public byte[] ResponseBuffer { get; private set; }
        public EmbedXrpcObject(UInt32 timeout, Send send, Assembly assembly,int maxBufferLen)
        {
            //IsEnableMataDataEncode = isEnableMataDataEncode;
            BufferLen = maxBufferLen;
            RequestBuffer= new byte[maxBufferLen];
            ResponseBuffer = new byte[maxBufferLen];
            var types = assembly.GetTypes();
            Assembly = assembly;
            foreach (var oldtype in types)
            {
                var responseServiceInfoAttr = oldtype.GetCustomAttribute<ResponseServiceInfoAttribute>();
                if (responseServiceInfoAttr != null)
                {
                    ServiceDescribe service = new ServiceDescribe();
                    service.Name = responseServiceInfoAttr.Name;
                    service.Service = (IService)assembly.CreateInstance(oldtype.FullName);
                    AllServices.Add(service);
                }
            }
            TimeOut = timeout;
            Send = send;

            ServiceThreadHandle = new Thread(ServiceThread);
            ServiceThreadHandle.IsBackground = true;
            ServiceThreadCancellationTokenSource = new CancellationTokenSource();

            SuspendTimer = new Timer(SuspendTimerCallback, this, Timeout.Infinite, Timeout.Infinite);
        }
        public UInt32 GetBufferCrc(byte[]buf,int start,int len)
        {
            CrcCalculate crcer=new CrcCalculate();
            crcer.Init();
            crcer.Compute(buf, start, len);
            crcer.Finish();
            return crcer.CurrentValue;
        }
        private void SuspendTimerCallback(object s)
        {
            EmbedXrpcObject server = s as EmbedXrpcObject;
            byte[] sendBytes = new byte[12];
            sendBytes[0] = (byte)(EmbedXrpcCommon.EmbedXrpcSuspendSid >> 0 & 0xff);
            sendBytes[1] = (byte)(EmbedXrpcCommon.EmbedXrpcSuspendSid >> 8 & 0xff);
            sendBytes[2] = (byte)(server.TimeOut >> 0 & 0xff);
            sendBytes[3] = (byte)((server.TimeOut >> 8 & 0xff) & (0x3F));
            sendBytes[3] |= ((byte)(ReceiveType.Response)) << 6;

            sendBytes[4] = (byte)(0);
            sendBytes[5] = (byte)(0);
            sendBytes[6] = (byte)(0);
            sendBytes[7] = (byte)(0);

            UInt32 bufCrc = GetBufferCrc(null, 8, 0);
            sendBytes[8] = (byte)(bufCrc >> 0 & 0xff);
            sendBytes[9] = (byte)(bufCrc >> 8 & 0xff);
            sendBytes[10] = (byte)(bufCrc >> 16 & 0xff);
            sendBytes[11] = (byte)(bufCrc >> 32 & 0xff);
            Send(sendBytes.Length, 0, sendBytes);
        }

        
        public void Start()
        {
            ServiceThreadHandle.Start();
        }
        public void Stop()
        {
            ServiceThreadCancellationTokenSource.Cancel();
            //ServiceThreadHandle.Abort();
        }
        public Task<RequestResponseState> Wait<T>(UInt32 sid,T response) where T: IEmbedXrpcSerialization
        {
            EmbeXrpcRawData recData;
            //response = default(T);
            Type res_t =typeof(T);
            
            var waitTask =Task.Run(() =>
            {
                RequestResponseState ret = RequestResponseState.ResponseState_Ok;
                while (true)
                {
                    if (MessageQueueOfRequestServiceHandle.Receive(out recData, TimeOut) != QueueStatus.OK)
                    {
                        return RequestResponseState.ResponseState_Timeout;
                    }
                    if (recData.Sid == EmbedXrpcCommon.EmbedXrpcSuspendSid)
                    {
                        Debug.WriteLine("{0}:sid== EmbedXrpcCommon.EmbedXrpcSuspendSid. this.timeout is:{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), TimeOut);
                        continue;
                    }
                    else if (recData.Sid == EmbedXrpcCommon.EmbedXrpcUnsupportedSid)
                    {
                        Debug.WriteLine("{0}:sid== EmbedXrpcCommon.EmbedXrpcUnsupportedSid. this.timeout is:{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), TimeOut);
                        ret = RequestResponseState.ResponseState_UnsupportedSid;
                    }
                    else if (sid != recData.Sid)
                    {
                        ret = RequestResponseState.ResponseState_SidError;
                    }
                    break;
                }
                if (ret == RequestResponseState.ResponseState_Ok)
                {
                    SerializationManager sm = new SerializationManager(Assembly, recData.Data, 0);
                    response.Deserialize(sm);
                }
                return ret;
            });
            
            return waitTask;
        }
        public UInt32 ReceivedMessage(UInt32 validDataLen, UInt32 cs_offset, byte[] allData)
        {
            QueueStatus queueStatus = QueueStatus.Empty;
            UInt16 serviceId = 0;
            UInt16 targettimeout = 0;
            ReceiveType rt = ReceiveType.Request;
            UInt32 data_offset = 0;
            UInt32 serviceDataLen = 0;
            UInt32 serviceBufCrc = UInt32.MaxValue;
            UInt32 selectCount = 0;
            UInt32 calBufCrc = 0;
            UInt32 embedxrpcDataLen = 0;

            data_offset += cs_offset;
            while (data_offset < validDataLen)
            {
                if ((data_offset + 12) > validDataLen)
                    return selectCount;
                serviceId = (UInt16)(allData[0 + data_offset] | allData[1 + data_offset] << 8);
                targettimeout = (UInt16)(allData[2 + data_offset] | ((allData[3 + data_offset] & 0x3f) << 8));
                //data = &alldata[12 + data_offset];
                //ReadOnlySpan<byte> data = alldata.AsSpan(12 + data_offset);
                rt = (ReceiveType)(allData[3 + data_offset] >> 6);
                serviceDataLen = (UInt32)(allData[4 + data_offset] | allData[5 + data_offset] << 8 | allData[6 + data_offset] << 16 | allData[7 + data_offset] << 24);
                serviceBufCrc = (UInt32)(allData[8 + data_offset] | allData[9 + data_offset] << 8 | allData[10 + data_offset] << 16 | allData[11 + data_offset] << 24);
                embedxrpcDataLen = serviceDataLen + 12;
                if ((embedxrpcDataLen) > (allData.Length - data_offset))
                {
                    return selectCount;
                }
                calBufCrc = GetBufferCrc(allData, (int)(12 + data_offset), (int)serviceDataLen);
                if (serviceBufCrc != calBufCrc)
                {
                    return selectCount;
                }
                EmbeXrpcRawData raw = new EmbeXrpcRawData();

                raw.Sid = serviceId;
                raw.DataLen = serviceDataLen;
                raw.TargetTimeOut = targettimeout;
                if (serviceDataLen > 0)
                {
                    raw.Data = new byte[serviceDataLen];
                    Array.Copy(allData, 12 + data_offset, raw.Data, 0, serviceDataLen);
                }
                //sqr:
                if (rt == ReceiveType.Response)
                {
                    queueStatus = MessageQueueOfRequestServiceHandle.Send(raw);
                    if(queueStatus== QueueStatus.OK)
                    {
                        selectCount++;
                    }
                }
                else if (rt == ReceiveType.Request) // server
                {
                    queueStatus = ServiceQueueHandle.Send(raw);
                    if (queueStatus == QueueStatus.OK)
                    {
                        selectCount++;
                    }
                }
                data_offset += embedxrpcDataLen;
            }
            return selectCount;
        }
        private void ServiceThread()
        {
            EmbeXrpcRawData recData;
            ServiceInvokeParameter serviceInvokeParameter =new ServiceInvokeParameter();
            bool isFindService=false;
            //try
            {
                while (true)
                {
                    if (ServiceQueueHandle.Receive(out recData, 10) == QueueStatus.OK)
                    {
                        isFindService = false;
                        for (int i = 0; i < AllServices.Count; i++)
                        {
                            if (AllServices[i].Service.GetSid() == recData.Sid)
                            {
                                isFindService = true;
                                SerializationManager rsm = new SerializationManager(Assembly, recData.Data,0);
                                SerializationManager sendsm = new SerializationManager(Assembly, ResponseBuffer,12);

                                //Console.WriteLine($"get client timeout value{recData.TargetTimeOut}");
                                //SuspendTimer.Change(recData.TargetTimeOut / 2, recData.TargetTimeOut / 2);.
                                serviceInvokeParameter.RpcObject = this;
                                serviceInvokeParameter.TargetTimeOut = recData.TargetTimeOut;
                                var exec_task= AllServices[i].Service.Invoke(serviceInvokeParameter,
                                    rsm,
                                    sendsm);
                                exec_task.Wait();
                                SuspendTimer.Change(Timeout.Infinite, Timeout.Infinite);//手动关闭 怕用户忘了

                                //lock (ObjectMutex)
                                {
                                    int responseObject_dataLen = sendsm.Index - 12;
                                    if (responseObject_dataLen > 0)//
                                    {
                                        ResponseBuffer[0] = (byte)(recData.Sid >> 0 & 0xff);
                                        ResponseBuffer[1] = (byte)(recData.Sid >> 8 & 0xff);
                                        ResponseBuffer[2] = (byte)(TimeOut >> 0 & 0xff);
                                        ResponseBuffer[3] = (byte)((TimeOut >> 8 & 0xff) & (0x3F));
                                        ResponseBuffer[3] |= ((byte)(ReceiveType.Response)) << 6;

                                        ResponseBuffer[4]= (byte)(responseObject_dataLen >> 0 & 0xff);
                                        ResponseBuffer[5] = (byte)(responseObject_dataLen >> 8 & 0xff);
                                        ResponseBuffer[6] = (byte)(responseObject_dataLen >> 16 & 0xff);
                                        ResponseBuffer[7] = (byte)(responseObject_dataLen >> 24 & 0xff);

                                        UInt32 bufcrc = GetBufferCrc(sendsm.Buf, 12, responseObject_dataLen);

                                        ResponseBuffer[8] = (byte)(bufcrc >> 0 & 0xff);
                                        ResponseBuffer[9] = (byte)(bufcrc >> 8 & 0xff);
                                        ResponseBuffer[10] = (byte)(bufcrc >> 16 & 0xff);
                                        ResponseBuffer[11] = (byte)(bufcrc >> 24 & 0xff);

                                        Send(sendsm.Index, 0, ResponseBuffer);
                                    }
                                }
                                break;
                            }
                        }
                        if (isFindService == false)
                        {
                            byte[] sendBytes = new byte[12];
                            sendBytes[0] = (byte)(EmbedXrpcCommon.EmbedXrpcUnsupportedSid >> 0 & 0xff);
                            sendBytes[1] = (byte)(EmbedXrpcCommon.EmbedXrpcUnsupportedSid >> 8 & 0xff);
                            sendBytes[2] = (byte)(this.TimeOut >> 0 & 0xff);
                            sendBytes[3] = (byte)((this.TimeOut >> 8 & 0xff) & (0x3F));
                            sendBytes[3] |= ((byte)(ReceiveType.Response)) << 6;

                            sendBytes[4] = (byte)(0 >> 0 & 0xff);
                            sendBytes[5] = (byte)(0 >> 8 & 0xff);
                            sendBytes[6] = (byte)(0 >> 16 & 0xff);
                            sendBytes[7] = (byte)(0 >> 24 & 0xff);

                            UInt32 bufcrc = GetBufferCrc(new byte[0], 0, 0);

                            sendBytes[8] = (byte)(bufcrc >> 0 & 0xff);
                            sendBytes[9] = (byte)(bufcrc >> 8 & 0xff);
                            sendBytes[10] = (byte)(bufcrc >> 16 & 0xff);
                            sendBytes[11] = (byte)(bufcrc >> 24 & 0xff);


                            Send(sendBytes.Length, 0, sendBytes);
                        }
                    }
                    if(ServiceThreadCancellationTokenSource.IsCancellationRequested==true)
                    {
                        break;
                    }
                }
            }
            //catch (Exception e)
            {
            //    Console.WriteLine($"{e.Message}");
            }
        }
    }
}
