using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示8个字节无符号整数
    /// </summary>
    public sealed class ULongItem : SecsItemBase<ulong[]>
    {
        public ULongItem(ulong[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.U8;
        public override int ItemLength => Value.Length * 8;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length * 8];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                RawDataBytes[1 + itemLengthBytes.Length + i * 8] = (byte)(Value[i] >> 56);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 1] = (byte)((Value[i] >> 48) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 2] = (byte)((Value[i] >> 40) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 3] = (byte)((Value[i] >> 32) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 4] = (byte)((Value[i] >> 24) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 5] = (byte)((Value[i] >> 16) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 6] = (byte)((Value[i] >> 8) & 0xFF);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 7] = (byte)(Value[i] & 0xFF);
            }

            return RawDataBytes;
        }
    }
}
