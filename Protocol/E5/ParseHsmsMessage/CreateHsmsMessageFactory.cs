using NGemToolKit.Communication;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

///  -------消息组成-------
///    1、消息总长度4个字节
///    2、消息头10个字节
///    3、消息内容N个字节
///  ----------------------

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 创建Hsms详细工厂
    /// </summary>
    public  static class CreateHsmsMessageFactory
    {
        /// <summary>
        /// 创建消息 
        /// </summary>
        /// <param name="messageBytes">消息字节</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task<IHSMSMessage> CreateHsmsMessageAsync(byte[] messageBytes)
        {
            if (messageBytes.Length < 14 || messageBytes==null)
            {
                throw new Exception($"消息长度必须大于等于14，实际接收消息长度：{(messageBytes.Length)}");
            }
            try
            {
                //先解析出消息的总长度
                uint messageTotalLength = BitConverter.ToUInt32(messageBytes,0);
                if (messageTotalLength < 10)
                {
                    throw new Exception($"创建HSMSMessage消息失败,消息总长度必须大于等于10，实际长度为[{messageTotalLength}]");
                }

                /*******解析10个字节头******/
                //设备ID
                ushort deviceID = BitConverter.ToUInt16(messageBytes,5);

                //Stream
                byte stream = (byte)(messageBytes[6] & 0x7f);

                //是否需要回复
                bool reply = (messageBytes[6] >> 7) == 1;

                //Function
                byte function = messageBytes[7];

                //编码类型
                byte ptype = messageBytes[8];

                //SessionType
                byte stype = messageBytes[9];

                //系统字节
                uint systemByte = BitConverter.ToUInt32(messageBytes,10);

                //判断是什么类型的消息
                if (messageTotalLength == 10 && stype!=(byte)SessionType.DataMessage)
                {
                    //创建控制消息
                    return CreateControlMessage((SessionType)stype, deviceID,systemByte);
                }
                else
                {
                    //创建数据消息
                    byte[] databytes = messageBytes.Skip(14).ToArray();

                    //创建Item
                    ISecsItem secsItem = await CreateItemFactory.CreateItemFromBytesAsync(databytes);

                    //返回数据消息
                    return new DataMessage(stream,function,reply,deviceID,systemByte, secsItem);
                }

            }
            catch
            {
                throw;
            }
        }

        private static IHSMSMessage CreateControlMessage(SessionType type,uint deviceID,uint systemByte)
        {
            switch (type)
            {
                case SessionType.SelectReq:
                    break;
                case SessionType.SelectRsp:
                    break;
                case SessionType.DeselectReq:
                    break;
                case SessionType.DeselectRsp:
                    break;
                case SessionType.LinkTestReq:
                    break;
                case SessionType.LinkTestRsp:
                    break;
                case SessionType.RejectReq:
                    break;
                case SessionType.SeperateReq:
                    break;
                default:
                    break;
            }
            return null;
        }
    }
}
