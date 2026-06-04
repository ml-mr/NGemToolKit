using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E5
{

    /// <summary>
    /// SecsItem抽象基类
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    public abstract class SecsItemBase<T> : ISecsItem 
    {
        protected SecsItemBase(T value)
        {
            Value = value;
        }

        /// <summary>
        ///  Item值
        /// </summary>

        public T Value { get; set; }

        /// <summary>
        /// 原数据字节数组
        /// </summary>
        protected byte[] RawDataBytes { get; set; }

        ///<inheritdoc/>
        public abstract FormatCode FmtCode { get; }

        ///<inheritdoc/>
        public abstract int ItemLength { get; }

        ///<inheritdoc/>
        public abstract IReadOnlyCollection<byte> GetRawBytes();

        /// <summary>
        /// 计算表示Item长度的字节
        /// 协议规定:
        /// 字节长度小于等于254时 头字节的第 1 和 2 bit 用 01表示
        /// 字节长度小于64000时 头字节的第 1 和 2 bit 用 10表示
        /// 字节长度小于799000时，头字节的第 1 和 2 bit 用 11表示
        /// </summary>
        /// <returns></returns>
        protected byte CalculateItemLengthByte()
        {
            if (ItemLength <= byte.MaxValue)
            {
                return (byte)((byte)FmtCode | 1);
            }
            else if (ItemLength <= ushort.MaxValue)
            {
                return (byte)((byte)FmtCode | 2);
            }
            else
            {
                return (byte)((byte)FmtCode | 3);
            }
        }

        /// <summary>
        /// 创建表示Item长度的字节数组
        /// 协议规定:
        /// 字节长度小于等于254时 表示Item长度用一个字节表示
        /// 字节长度小于64000时 表示Item长度用二个字节表示
        /// 字节长度小于799000时，表示Item长度用三个字节表示
        /// </summary>
        /// <returns></returns>
        protected byte[] BulidItemLength()
        {
            if (ItemLength <= byte.MaxValue)
            {
                return new byte[] { (byte)ItemLength };
            }
            else if (ItemLength <= ushort.MaxValue)
            {
                return new byte[] { (byte)(ItemLength >> 8), (byte)(ItemLength & 0xFF) };
            }
            else
            {
                return new byte[] { (byte)(ItemLength >> 16), (byte)((ItemLength >> 8) & 0xFF), (byte)(ItemLength & 0xFF) };
            }
        }

    }
}
