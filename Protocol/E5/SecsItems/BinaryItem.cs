using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示二进制Item
    /// </summary>
    public sealed class BinaryItem : SecsItemBase<byte[]>
    {
        public BinaryItem(byte[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.Binary;
        public override int ItemLength => Value.Length;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length];

            RawDataBytes[0] = CalculateItemLengthByte();

            itemLengthBytes.CopyTo(RawDataBytes,1);

            Value.CopyTo(RawDataBytes,1+ itemLengthBytes.Length);

            return RawDataBytes;
        }
    }
}
