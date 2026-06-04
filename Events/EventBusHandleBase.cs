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
    /// 事件处理器基类，提供了一个通用的事件处理方法，可以根据消息类型进行分发处理
    /// </summary>
    /// <typeparam name="TMessage"></typeparam>
    public abstract class EventBusHandleBase<TMessage> : IEventBusHandle<TMessage> where TMessage : IHSMSMessage
    {
        public async Task Handle(IHSMSMessage notification, CancellationToken cancellationToken)
        {
            if (notification is TMessage message)
            {
                await Handle(message, cancellationToken).ConfigureAwait(false);
            }
            else
            {
               // GemLog.Warn($"Message type mismatch: expected {typeof(TMessage).Name}, got {notification.GetType().Name}");
            }
        }

        public abstract Task Handle(TMessage message, CancellationToken cancellationToken);
    }
}
