using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    public sealed class LinktestReqMessage : HSMSMessageBase
    {
        public LinktestReqMessage(uint systemBytes)
        {
            SystemBytes = systemBytes;
            DeviceID = 0xffff;
        }

        public override byte HeaderByte2 => 0;

        public override byte HeaderByte3 => 0;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.LinkTestReq;

        public override ISecsItem SecsItem => null;
    }
}
