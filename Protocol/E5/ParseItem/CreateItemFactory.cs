using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 创建SECSItem工厂
    /// </summary>
    public static class CreateItemFactory
    {
        /// <summary>
        /// 异步创建SECSItem
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <returns>返回一个SECSItem</returns>
        /// <exception cref="Exception"></exception>
        public static async Task<ISecsItem> CreateItemFromBytesAsync(byte[] data)
        {
            try
            {
                using (MemoryStream buffer = new MemoryStream(data))
                {
                    //头字节
                    byte headByte = (byte)buffer.ReadByte();

                    // 项目长度
                    int itemLength = headByte.GetSecsItemLength();

                    // 格式代码
                    FormatCode fmtCode = headByte.ByteToFmtCode();

                    // 获取项目长度字段所表示的实际数据长度
                    byte[] lengthField = new byte[itemLength];

                    await buffer.ReadAsync(lengthField, 0, itemLength);

                    //负载长度
                    int payladLength = lengthField.GetItemLength();

                    if (fmtCode == FormatCode.List)
                    {
                        //如果是List则不判断负载长度
                        return await CreateListItem(buffer);
                    }
                    else
                    {
                        //判断负载长度和实际是否存在负载长度的字节
                        if (buffer.Position + payladLength > buffer.Length)
                        {
                            throw new Exception($"创建SecsItem失败,Item类型[{fmtCode}]:给出的Item负载字节长度为[{payladLength}],实际存在负载字节[{buffer.Length-buffer.Position}]");
                        }
                       return await CreateItem(fmtCode,buffer, payladLength);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"创建SecsItem失败:{ex.Message}", ex.InnerException);
            }
        }

        /// <summary>
        /// 创建Item
        /// </summary>
        /// <param name="fmtCode">项目代码</param>
        /// <param name="buffer">字节流</param>
        /// <param name="payladLength">需要读取的负载长度</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static async Task<ISecsItem> CreateItem(FormatCode fmtCode,MemoryStream buffer,int payladLength)
        {
            switch (fmtCode)
            {
                case FormatCode.Binary:
                    return await CreateBinaryItem(buffer, payladLength);
                case FormatCode.Boolean:
                    return await CreateBoolItem(buffer, payladLength);
                case FormatCode.Ascii:
                    return await CreateAsciiItem(buffer, payladLength);
                case FormatCode.MC:
                    return await CreateCharItem(buffer, payladLength);
                case FormatCode.I8:
                    return await CreateLongItem(buffer, payladLength);
                case FormatCode.I1:
                    return await CreateByteItem(buffer, payladLength);
                case FormatCode.I2:
                    return await CreateShortItem(buffer, payladLength);
                case FormatCode.I4:
                    return await CreateIntItem(buffer, payladLength);
                case FormatCode.F8:
                    return await CreateDoubleItem(buffer, payladLength);
                case FormatCode.F4:
                    return await CreateFloatItem(buffer, payladLength);
                case FormatCode.U8:
                    return await CreateULongItem(buffer, payladLength);
                case FormatCode.U1:
                    return await CreateSByteItem(buffer, payladLength);
                case FormatCode.U2:
                    return await CreateUShortItem(buffer, payladLength);
                case FormatCode.U4:
                    return await CreateUIntItem(buffer, payladLength);
                default:
                    throw new Exception($"不支持的FormatCode:{fmtCode}");
            }
        }
        private static async Task<ISecsItem> CreateByteItem(MemoryStream buffer, int payladLength)
        {
            byte[] paylad = new byte[payladLength];
            await buffer.ReadAsync(paylad, 0, payladLength);
            ISecsItem item = new ByteItem(paylad);
            return item;
        }
        private static async Task<ISecsItem> CreateSByteItem(MemoryStream buffer, int payladLength)
        {
            sbyte[] paylad = new sbyte[payladLength];
            ISecsItem item = new SByteItem(paylad);
            for (int i = 0; i < payladLength; i++)
            {
                paylad[i] = (sbyte)buffer.ReadByte();
            }
            return item;
        }
        private static async Task<ISecsItem> CreateShortItem(MemoryStream buffer, int payladLength)
        {
            short[] paylad = new short[payladLength / 2];
            ISecsItem item = new ShortItem(paylad);
            byte[] subData = new byte[2];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 2);
                paylad[i] = BitConverter.ToInt16(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateUShortItem(MemoryStream buffer, int payladLength)
        {
            ushort[] paylad = new ushort[payladLength / 2];
            ISecsItem item = new UShortItem(paylad);
            byte[] subData = new byte[2];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 2);
                paylad[i] = BitConverter.ToUInt16(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateIntItem(MemoryStream buffer, int payladLength)
        {
            int[] paylad = new int[payladLength / 4];
            ISecsItem item = new IntItem(paylad);
            byte[] subData = new byte[4];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 4);
                paylad[i] = BitConverter.ToInt32(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateUIntItem(MemoryStream buffer, int payladLength)
        {
            uint[] paylad = new uint[payladLength / 4];
            ISecsItem item = new UIntItem(paylad);
            byte[] subData = new byte[4];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 4);
                paylad[i] = BitConverter.ToUInt32(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateLongItem(MemoryStream buffer, int payladLength)
        {
            long[] paylad = new long[payladLength / 8];
            ISecsItem item = new LongItem(paylad);
            byte[] subData = new byte[8];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 8);
                paylad[i] = BitConverter.ToInt64(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateULongItem(MemoryStream buffer, int payladLength)
        {
            ulong[] paylad = new ulong[payladLength / 8];
            ISecsItem item = new ULongItem(paylad);
            byte[] subData = new byte[8];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 8);
                paylad[i] = BitConverter.ToUInt64(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateFloatItem(MemoryStream buffer, int payladLength)
        {
            float[] paylad = new float[payladLength / 4];
            ISecsItem item = new FloatItem(paylad);
            byte[] subData = new byte[4];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 4);
                paylad[i] = BitConverter.ToSingle(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateDoubleItem(MemoryStream buffer, int payladLength)
        {
            double[] paylad = new double[payladLength / 8];
            ISecsItem item = new DoubleItem(paylad);
            byte[] subData = new byte[8];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 8);
                paylad[i] = BitConverter.ToDouble(subData, 0);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateAsciiItem(MemoryStream buffer, int payladLength)
        {
            byte[] paylad = new byte[payladLength];
            await buffer.ReadAsync(paylad,0, payladLength);
            string data = Encoding.ASCII.GetString(paylad);
            ISecsItem item = new AsciiItem(data);
            return item;
        }
        private static async Task<ISecsItem> CreateCharItem(MemoryStream buffer, int payladLength)
        {
            //读取字符编码类型
            byte[] codeTypeBytes = new byte[2];
            await buffer.ReadAsync(codeTypeBytes, 0, 2);

            //解析字符编码类型
            MutliCharCodeType codeType = (MutliCharCodeType)BitConverter.ToUInt16(codeTypeBytes,0);

            string[] paylad = new string[payladLength / 2];
            ISecsItem item = new MutliCharItem(paylad, codeType);
            byte[] subData = new byte[2];
            for (int i = 0; i < paylad.Length; i++)
            {
                await buffer.ReadAsync(subData, 0, 2);
                paylad[i] = Encoding.Unicode.GetString(subData);
            }
            return item;
        }
        private static async Task<ISecsItem> CreateBinaryItem(MemoryStream buffer, int payladLength)
        {
            byte[] paylad = new byte[payladLength];
            await buffer.ReadAsync(paylad,0, payladLength);
            return new BinaryItem(paylad);
        }
        private static async Task<ISecsItem> CreateBoolItem(MemoryStream buffer, int payladLength)
        {
            bool[] paylad = new bool[payladLength];
            ISecsItem item = new BooleanItem(paylad);
            for (int i = 0; i < payladLength; i++)
            {
                paylad[i] = buffer.ReadByte() == 1;
            }
            return item;
        }

        private static async Task<ISecsItem> CreateListItem(MemoryStream buffer)
        {
            ListItem listItem = new ListItem();

            //整个字节流的长度
            long endOffset = buffer.Length;

            //递归创建Item
            while (buffer.Position < endOffset)
            {
                ISecsItem childItem;

                // 读取Head字节
                int headerByteInt = buffer.ReadByte();
                if (headerByteInt == -1)
                {
                    break; // 正常结束或异常中断
                }
                //头字节
                byte headerByte = (byte)headerByteInt;

                // 解析格式代码
                FormatCode fmtCode = headerByte.ByteToFmtCode();
                //获取Item包含的字节
                int lenFieldSize = headerByte.GetSecsItemLength();

                //读取长度字段
                if (buffer.Position + lenFieldSize > endOffset)
                {
                    throw new Exception($"List item truncated at pos {buffer.Position}: Cannot read length field ({lenFieldSize} bytes needed).");
                }

                //接下来的数据区域的字节数
                byte[] dataFieldBytes = new byte[lenFieldSize];
                int readLen = await buffer.ReadAsync(dataFieldBytes, 0, lenFieldSize);
                if (readLen != lenFieldSize) throw new Exception("Failed to read length field.");

                // 5. 解析出该子项的实际数据长度 (Data Length)
                // 注意：如果子项是 List，这个长度表示其内部所有子项的数量
                int dataLength = dataFieldBytes.GetItemLength();

                // 6. 边界检查：确保剩余缓冲区足够容纳数据部分
                if (buffer.Position + dataLength > endOffset)
                {
                    throw new Exception($"List item truncated at pos {buffer.Position}: Data length ({dataLength}) exceeds remaining buffer.");
                }

                //判断是否为List
                if (fmtCode == FormatCode.List)
                {
                    //如果为List，需要将整个字节流作为参数传入
                    childItem = await CreateListItem(buffer);
                }
                else
                {
                    childItem = await CreateItem(fmtCode, buffer, dataLength);
                }
                listItem.AddItem(childItem);
            }

            return listItem;
        }
    }
}
