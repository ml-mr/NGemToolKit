using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    public sealed class SByteItem : SecsItemBase<sbyte[]>
    {
        public SByteItem(sbyte[] value) : base(value)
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

            Value.Select(x => (byte)x).ToArray().CopyTo(RawDataBytes,(1 + itemLengthBytes.Length));

            return RawDataBytes;
        }
    }
}
