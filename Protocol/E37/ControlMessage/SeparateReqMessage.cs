using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// <summary>
    /// 断开通信请求
    /// </summary>
    public sealed class SeparateReqMessage : HSMSMessageBase
    {
        public SeparateReqMessage(ushort deviceID, uint systemBytes)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
        }

        public override byte HeaderByte2 => 0;

        public override byte HeaderByte3 => 0;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.SeperateReq;

        public override ISecsItem SecsItem => null;
    }
}
