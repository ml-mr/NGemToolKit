using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// 消息基类
    /// </summary>
    public abstract class HSMSMessageBase : IHSMSMessage
    {
        protected HSMSMessageBase()
        {

        }
        ///<inheritdoc>
        public ushort DeviceID { get; protected set; }

        ///<inheritdoc>
        public abstract byte HeaderByte2 { get; }

        ///<inheritdoc>
        public abstract byte HeaderByte3 { get; }

        ///<inheritdoc>
        public abstract byte PType { get; }

        ///<inheritdoc>
        public abstract byte SType { get; }

        ///<inheritdoc>
        public uint SystemBytes { get; protected set; }

        ///<inheritdoc>
        public abstract ISecsItem SecsItem { get; }

        ///<inheritdoc>
        public int MessageLength => 10 + (SecsItem?.GetRawBytes().Count ?? 0);

        /// <summary>
        /// 获取发送字节数据
        /// </summary>
        /// <returns></returns>
        public ReadOnlyCollection<byte> GetBytes()
        {
            List<byte> bytes = new List<byte>(4+MessageLength);

            //消息长度
            bytes.AddRange(BitConverter.GetBytes(MessageLength).Reverse());

            //消息头字节
            bytes.AddRange(BitConverter.GetBytes(DeviceID).Reverse());
            bytes.Add(HeaderByte2);
            bytes.Add(HeaderByte3);
            bytes.Add(PType);
            bytes.Add(SType);
            bytes.AddRange(BitConverter.GetBytes(SystemBytes));

            //消息体字节
            if (SecsItem != null)
            {
                bytes.AddRange(SecsItem.GetRawBytes());
            }
            return new ReadOnlyCollection<byte>(bytes.ToArray());
        }
    }
}
