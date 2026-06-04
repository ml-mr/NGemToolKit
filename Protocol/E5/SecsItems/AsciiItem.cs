using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示string Item
    /// </summary>
    public sealed class AsciiItem : SecsItemBase<string>
    {
        public AsciiItem(string value) : base(value)
        {

        }

        public override FormatCode FmtCode => FormatCode.Ascii;

        public override int ItemLength => Value.Length;

        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length];

            RawDataBytes[0] = CalculateItemLengthByte();

            itemLengthBytes.CopyTo(RawDataBytes,1);

            byte[] asciiBytes = Encoding.ASCII.GetBytes(Value);

            asciiBytes.CopyTo(RawDataBytes, 1 + itemLengthBytes.Length);

            return RawDataBytes;
        }
    }
}
