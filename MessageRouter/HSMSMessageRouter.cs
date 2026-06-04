using MediatR;
using NGemToolKit.Events;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.MessageRouter
{
    /// <summary>
    /// 消息路由器:主要负责消息的路由
    /// </summary>
    internal sealed class HSMSMessageRouter : IMessageRouter
    {

        public HSMSMessageRouter(IMediator mediator, ConcurrentDictionary<HSMSMessageRouterAttr, IEventBusHandle<IHSMSMessage>> handerDic)
        {
            EventHanders = handerDic;
            _mediator = mediator;
        }
        public HSMSMessageRouter(IMediator mediator)
        {
            _mediator = mediator;
            EventHanders = new ConcurrentDictionary<HSMSMessageRouterAttr, IEventBusHandle<IHSMSMessage>>();
        }

        /// <summary>
        /// 同步访问消息路由器的信号量，确保在同一时间只有一个线程能够访问消息路由器进行消息路由操作
        /// </summary>
        private readonly SemaphoreSlim _routeSemaphore = new SemaphoreSlim(1, 1);

        /// <summary>
        ///  事件处理器字典，键为消息路由特性，值为对应的事件处理器实例
        /// </summary>
        private ConcurrentDictionary<HSMSMessageRouterAttr, IEventBusHandle<IHSMSMessage>> EventHanders { get; set; }

        //消息推送器
        private readonly IMediator _mediator;

        /// <summary>
        /// 消息路由
        /// </summary>
        /// <param name="message">hsms消息</param>
        /// <returns></returns>
        public async Task RouterMessageAsync(IHSMSMessage message, CancellationToken token)
        {
            await _routeSemaphore.WaitAsync(token).ConfigureAwait(false);
            try
            {


                //控制类型的消息
                if (message is ControlMessageBase controlMsg)
                {

                }
                //数据消息
                else
                {
                    //1、构建消息路由特性
                    HSMSMessageRouterAttr attr = new HSMSMessageRouterAttr(message.HeaderByte2, message.HeaderByte3);

                    //2、根据特性获取对应的事件处理器
                    if (EventHanders.TryGetValue(attr, out IEventBusHandle<IHSMSMessage> handler))
                    {
                        //3、如果存在对应的事件处理器，则将消息发送到事件处理器进行处理
                        await handler.Handle(message, token).ConfigureAwait(false);
                    }
                    else
                    {
                        //4、如果不存在对应的事件处理器，则可以选择记录日志、抛出异常或执行其他适当的操作
                        //例如，记录未找到处理器的消息信息
                        Console.WriteLine($"No event handler found for message with Stream: {attr.Stream}, Function: {attr.Function}");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                _routeSemaphore.Release();
            }
        }


        /// <summary>
        /// 注册事件处理器
        /// </summary>
        /// <param name="attr"></param>
        /// <param name="handler"></param>
        public void RegisterEventHandler(HSMSMessageRouterAttr attr, IEventBusHandle<IHSMSMessage> handler)
        {
            EventHanders.TryAdd(attr, handler);
        }

        /// <summary>
        /// 注册事件处理器
        /// </summary>
        /// <param name="handerDic"></param>
        public void RegisterEventHandler(IDictionary<HSMSMessageRouterAttr, IEventBusHandle<IHSMSMessage>> handerDic)
        {
            foreach (var kvp in handerDic)
            {
                EventHanders.TryAdd(kvp.Key, kvp.Value);
            }
        }
    }
}
