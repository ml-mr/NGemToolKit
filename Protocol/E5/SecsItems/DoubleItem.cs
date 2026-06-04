using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示8字节浮点型
    /// </summary>
    public sealed class DoubleItem : SecsItemBase<double[]>
    {
        public DoubleItem(double[] value) : base(value)
        {
        }
        public override FormatCode FmtCode => FormatCode.F8;
        public override int ItemLength => Value.Length * 8;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length + Value.Length * 8];

            RawDataBytes[0] = CalculateItemLengthByte();
            itemLengthBytes.CopyTo(RawDataBytes,1);
            for (int i = 0; i < Value.Length; i++)
            {
                var convertBytes = BitConverter.GetBytes(Value[i]);
                RawDataBytes[1 + itemLengthBytes.Length + i * 8] = convertBytes[0];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 1] = convertBytes[1];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 2] = convertBytes[2];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 3] = convertBytes[3];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 4] = convertBytes[4];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 5] = convertBytes[5];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 6] = convertBytes[6];
                RawDataBytes[1 + itemLengthBytes.Length + i * 8 + 7] = convertBytes[7];
            }
            return RawDataBytes;
        }
    }
}
