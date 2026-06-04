using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// <summary>
    /// 建立HSMS通信消息请求
    /// </summary>
    public sealed class SelectReqMessage : HSMSMessageBase
    {

        public SelectReqMessage(ushort deviceID, uint systemBytes)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
        }

        public override byte HeaderByte2 => 0;

        public override byte HeaderByte3 => 0;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.SelectReq;

        public override ISecsItem SecsItem => null;
    }
}
