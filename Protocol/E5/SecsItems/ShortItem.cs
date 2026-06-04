using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示2个字节有符号整数
    /// </summary>
    public sealed class ShortItem : SecsItemBase<short[]>
    {
        public ShortItem(short[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.I2;
        public override int ItemLength => Value.Length * 2;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length * 2];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                RawDataBytes[1 + itemLengthBytes.Length + i * 2] = (byte)(Value[i] >> 8);
                RawDataBytes[1 + itemLengthBytes.Length + i * 2 + 1] = (byte)(Value[i] & 0xFF);
            }
            return RawDataBytes;
        }
    }
}
