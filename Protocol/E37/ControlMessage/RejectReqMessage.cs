using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37.ControlMessage
{
    /// <summary>
    /// 拒绝消息请求。当接收方无法处理收到的消息时，
    /// 发送RejectReq消息以通知发送方消息被拒绝，并提供拒绝的原因代码和被拒绝的消息类型。
    /// </summary>
    public sealed class RejectReqMessage : HSMSMessageBase
    {
        public RejectReqMessage(ushort deviceID, uint systemBytes, byte rejectMessageType, byte reasonCode)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
            RejectReasonCode = reasonCode;
            RejectMessageType = rejectMessageType;

        }
        /// <summary>
        /// 拒绝的原因代码
        /// </summary>
        private readonly byte RejectReasonCode;

        /// <summary>
        /// 拒绝的消息类型，指示被拒绝的消息类型，以便发送方知道哪个消息被拒绝了
        /// </summary>
        private readonly byte RejectMessageType;

        public override byte HeaderByte2 => RejectMessageType;

        public override byte HeaderByte3 => RejectReasonCode;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.RejectReq;

        public override ISecsItem SecsItem => null;
    }
}
