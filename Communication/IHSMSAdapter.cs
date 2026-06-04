using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NGemToolKit.Communication
{
    /// <summary>
    /// HSMS通信适配器接口
    /// </summary>
    internal interface IHSMSAdapter:IDisposable
    {
        /// <summary>
        /// 发送不需要HSMS消息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Task SendAsync(IHSMSMessage message);

        /// <summary>
        /// 发送需要回复的HSMS消息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Task<IHSMSMessage> SendWaitReplyAsync(IHSMSMessage message);

        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        Task ConnectAsync();

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns></returns>
        Task DisconnectAsync();

        /// <summary>
        /// 是否已连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 异步接收消息事件
        /// </summary>
        //event Func<IHSMSMessage, Task> MessageReceivedAsync;
    }
}
