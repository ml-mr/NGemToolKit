using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// <summary>
    /// 数据消息类
    /// </summary>
    public  class DataMessage : HSMSMessageBase
    {
        public DataMessage(byte stream, byte function, bool waitReply, ushort deviceID, uint systemBytes)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
            WaitReply = waitReply;
            Function = function;
            Stream = stream;
        }
        public DataMessage(byte stream, byte function, bool waitReply, ushort deviceID, uint systemBytes,ISecsItem item)
        {
            DeviceID = deviceID;
            SystemBytes = systemBytes;
            WaitReply = waitReply;
            Function = function;
            Stream = stream;
            Item= item ?? throw new ArgumentNullException(nameof(item));
        }

        public  ISecsItem Item { get; set; }

        /// <summary>
        /// 是否需要等待回复消息
        /// </summary>
        public bool WaitReply { get; private set; }

        /// <summary>
        /// 流
        /// </summary>
        public byte Stream { get; private set; }

        /// <summary>
        /// 功能
        /// </summary>
        public byte Function { get; private set; }

        public override byte HeaderByte2 => (byte)(WaitReply==true?Stream & 0x7F: Stream);

        public override byte HeaderByte3 => Function;

        public override byte PType => (byte)PresentationType.SECSII;

        public override byte SType => (byte)SessionType.DataMessage;

        public override ISecsItem SecsItem => Item;
    }
}
