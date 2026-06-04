using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示4字节浮点型
    /// </summary>
    public sealed class FloatItem : SecsItemBase<float[]>
    {
        public FloatItem(float[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.F4;
        public override int ItemLength => Value.Length * 4;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length * 4];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                var convertBytes = BitConverter.GetBytes(Value[i]);

                RawDataBytes[1 + itemLengthBytes.Length + i * 4] = convertBytes[0];
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 1] = convertBytes[1];
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 2] = convertBytes[2];
                RawDataBytes[1 + itemLengthBytes.Length + i * 4 + 3] = convertBytes[3];
            }
            return RawDataBytes;
        }
    }
}
