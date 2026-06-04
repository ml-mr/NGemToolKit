using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    internal static class SecsItemExtension
    {
        /// <summary>
        /// 获取项目代码
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static FormatCode ByteToFmtCode(this byte source)
        {
            return (FormatCode)(source >> 2);
        }

        /// <summary>
        /// 获取项目长度
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static int GetSecsItemLength(this byte source)
        {
            return source & 0x03;
        }

        /// <summary>
        /// 根据项目的字节数量获取Item长度
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static int GetItemLength(this byte[] source)
        {
            // 根据项目长度字段的字节数，读取对应的数值
            if (source.Length == 1)
            {
                return source[0];
            }
            else if (source.Length == 2)
            {
                // 如果协议规定是大端序 (Big-Endian)，需要转换。
                return BitConverter.ToInt16(source.Reverse().ToArray(),0);
            }
            else if (source.Length == 3)
            {
                byte[] bytes = new byte[4];
                bytes[0] = 0;
                source.CopyTo(bytes,1);

                return  BitConverter.ToInt32(bytes,0);
            }
            else
            {
                // 处理无效的 itemLength 值
                throw new ArgumentException($"Invalid item length: {source.Length}. Expected 1, 2, 3.");
            }
        }

        /// <summary>
        /// 通过FormatCode 拿到该类型需要的字节数
        /// </summary>
        /// <param name="code">类型Code</param>
        /// <returns>字节长度</returns>
        /// <exception cref="Exception">不支持的Code</exception>
        public static int GetByteLengthByFmtCode(this FormatCode code)
        {
            switch (code)
            {
                case FormatCode.U1:
                case FormatCode.I1:
                case FormatCode.List:
                case FormatCode.Binary:
                case FormatCode.Boolean:
                case FormatCode.Ascii:
                    return 1;
                case FormatCode.MC:
                case FormatCode.U2:
                case FormatCode.I2:
                    return 2;
                case FormatCode.I4:
                case FormatCode.F4:
                case FormatCode.U4:
                    return 4;
                case FormatCode.I8:
                case FormatCode.U8:
                case FormatCode.F8:
                    return 8;
                default:
                    throw new Exception("不支持该类型的FormatCode");
            }
        }
    }
}
