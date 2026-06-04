using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示bool
    /// </summary>
    public sealed class BooleanItem : SecsItemBase<bool[]>
    {
        public BooleanItem(bool[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.Boolean;
        public override int ItemLength => Value.Length;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                RawDataBytes[1 + itemLengthBytes.Length + i] = (byte)(Value[i] == true ? 1 : 0);
            }
            return RawDataBytes;
        }
    }
}
