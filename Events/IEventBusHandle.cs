using MediatR;
using NGemToolKit.Log;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.Events
{
    /// <summary>
    /// 事件处理器接口，所有需要进行事件处理的业务都需要继承该接口
    /// </summary>
    /// <typeparam name="TMessage"></typeparam>
    internal interface IEventBusHandle<TMessage>:INotificationHandler<IHSMSMessage> where TMessage : IHSMSMessage
    {
      
    }
}
