using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37.ControlMessage
{
    /// <summary>
    /// 断开连接请求
    /// </summary>
    public sealed class DeselectReqMessage : HSMSMessageBase
    {
        public DeselectReqMessage(ushort deviceID, uint systemBytes)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
        }

        public override byte HeaderByte2 => 0;

        public override byte HeaderByte3 => 0;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.DeselectRsp;

        public override ISecsItem SecsItem => null;
    }
}
