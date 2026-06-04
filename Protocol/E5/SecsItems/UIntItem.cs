using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示4字节无符号整数
    /// </summary>
    public sealed class UIntItem : SecsItemBase<uint[]>
    {
        public UIntItem(uint[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.U4;
        public override int ItemLength => Value.Length * 4;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length * 4];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                RawDataBytes[1 + itemLengthBytes.Length + i * 4] = (byte)(Value[i] >> 24);
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 1] = (byte)((Value[i] >> 16) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 2] = (byte)((Value[i] >> 8) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 3] = (byte)(Value[i] & 0xFF);
            }
            return RawDataBytes;
        }
    }
}
