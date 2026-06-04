using MediatR;
using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /*
             ******************组成规则****************************
               /// 0-3        MessageLength
               /// 4          Session ID(DeviceID)
               /// 5          Stream
               /// 6          Function
               /// 7          PType
               /// 8          SType
               /// 9-13       System Bytes
               /// 14-N       SECSItem 
             ******************************************************
    */

    /// <summary>
    /// E37协议：消息接口
    /// </summary>
    public interface IHSMSMessage:INotification
    {
        /// <summary>
        /// 设备ID，协议中也叫SessionID
        /// 字节顺序：大端序
        /// </summary>
        ushort DeviceID { get; }

        /// <summary>
        /// 报文头的第2个字节
        /// ①当该消息类型为控制消息时,就表示为控制消息类型的枚举值
        /// ②当该消息类型为数据消息时,就表示为Steram的类型，并且该字节需要和是否期望回复WBit搭配使用
        /// WBit:
        /// 1、当表示为请求时，如果期望服务端回复消息，需要将该位置为1，否则就将该位置为0
        /// 2、当表示为回复时，该位必须表示为0
        /// </summary>
        byte HeaderByte2 { get; }

        /// <summary>
        /// 报文头的第3个字节
        /// ①当该消息类型为控制消息时，就表示为0或者其他状态Code
        /// ②当该消息类型为数据消息时，就表示为Function
        /// </summary>
        byte HeaderByte3 { get; }

        /// <summary>
        /// 协议中标定为编码类型，目前固定为0：不分是控制消息还是数据消息
        /// </summary>
        byte PType { get; }

        /// <summary>
        /// 表示消息的类型
        /// ①数据消息固定为0
        /// ②其他类型的控制消息
        /// </summary>
        byte SType { get; }

        /// <summary>
        /// 协议中表示为标识一次通信事务的唯一ID
        /// </summary>
        uint SystemBytes { get; }

        /// <summary>
        /// 消息内容：只有为数据消息时,有具体的内容,控制消息为空
        /// </summary>
        ISecsItem SecsItem { get; }

        /// <summary>
        /// 获取所有需要发送的字节
        /// </summary>
        /// <returns></returns>
         ReadOnlyCollection<byte> GetBytes();

        /// <summary>
        /// 消息长度
        /// </summary>
         int MessageLength { get; }
    }
}
