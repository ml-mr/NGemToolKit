using MediatR;
using NGemToolKit.Communication;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.MessageRouter
{
    /// <summary>
    /// 消息路由接口
    /// </summary>
    internal interface IMessageRouter
    {
        /// <summary>
        /// 异步路由消息
        /// </summary>
        /// <param name="message">Hsms消息</param>
        /// <returns></returns>
        Task RouterMessageAsync(IHSMSMessage message,CancellationToken token);
    }
}
