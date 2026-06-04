using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示值为Byte的Item
    /// </summary>
    public sealed class ByteItem : SecsItemBase<byte[]>
    {
        public ByteItem(byte[] value) : base(value)
        {

        }
        public override FormatCode FmtCode => FormatCode.I1;

        public override int ItemLength => Value.Length;

        public override IReadOnlyCollection<byte> GetRawBytes()
        {

            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length];

            RawDataBytes[0] = CalculateItemLengthByte();

            itemLengthBytes.CopyTo(RawDataBytes,1);

            Value.CopyTo(RawDataBytes,1 + itemLengthBytes.Length);

            return RawDataBytes;
        }
    }
}
