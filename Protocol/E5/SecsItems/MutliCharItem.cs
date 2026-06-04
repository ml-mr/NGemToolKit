using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 表示2字节 字符
    /// </summary>
    public sealed class MutliCharItem : SecsItemBase<string[]>
    {
        public MutliCharItem(string[] value, MutliCharCodeType codeType= MutliCharCodeType.Unicode) : base(value)
        {
            CodeType = codeType;
        }
        public override FormatCode FmtCode => FormatCode.MC;

        /// <summary>
        /// 编码类型
        /// </summary>
        public MutliCharCodeType CodeType { get; private set; }
        public override int ItemLength => Value.Length * 2+2;
        public override IReadOnlyCollection<byte> GetRawBytes()
        {
            var itemLengthBytes = BulidItemLength();

            RawDataBytes = new byte[1 + itemLengthBytes.Length +2+ Value.Length * 2];

            //编码类型占2字节
            byte[] CodeBytes = BitConverter.GetBytes((ushort)CodeType);

            RawDataBytes[0] = CalculateItemLengthByte();

            CodeBytes.CopyTo(RawDataBytes, 1);
            itemLengthBytes.CopyTo(RawDataBytes,3);
            for (int i = 0; i < Value.Length; i++)
            {
                switch (CodeType)
                {
                    default:
                    case MutliCharCodeType.None:
                    case MutliCharCodeType.Unicode:
                        Encoding.Unicode.GetBytes(Value[i]).CopyTo(RawDataBytes, 1 + itemLengthBytes.Length + i * 2);
                        break;
                    case MutliCharCodeType.UTF8:
                        Encoding.UTF8.GetBytes(Value[i]).CopyTo(RawDataBytes, 1 + itemLengthBytes.Length + i * 2);
                        break;
                    case MutliCharCodeType.Ascii:
                        Encoding.ASCII.GetBytes(Value[i]).CopyTo(RawDataBytes, 1 + itemLengthBytes.Length + i * 2);
                        break;
                }
                
            }
            
            return RawDataBytes;
        }
    }
}
