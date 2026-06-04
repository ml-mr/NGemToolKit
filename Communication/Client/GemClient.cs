using Microsoft.Extensions.Logging;
using NGemToolKit.MessageRouter;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.Communication.Client
{
    /// <summary>
    /// GemClient:基于Gem协议的HSMS通信客户端
    /// </summary>
    internal class GemClient : IHSMSAdapter
    {
        public GemClient(ILogger logger,IMessageRouter router, HsmsCommunicationOptions communicationOptions)
        {
            _gemLogger = logger ?? throw new ArgumentNullException(nameof(logger));
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _communicationOptions = communicationOptions;
            _pipe = new Pipe();
            
        }

        /// <summary>
        /// 记录通信日志
        /// </summary>
        private readonly ILogger _gemLogger;

        /// <summary>
        /// 消息路由器
        /// </summary>
        private readonly IMessageRouter _router;

        /// <summary>
        /// 通信选项
        /// </summary>
        private readonly HsmsCommunicationOptions _communicationOptions;

        /// <summary>
        /// TCP客户端
        /// </summary>
        private TcpClient Client { get; set; }

        /// <summary>
        /// 网络流
        /// </summary>
        private NetworkStream Stream { get; set; }

        /// <summary>
        /// 管道写入器
        /// </summary>
        private PipeWriter Writer => _pipe.Writer;

        /// <summary>
        /// 管道读取器
        /// </summary>
        private PipeReader Reader => _pipe.Reader;

        /// <summary>
        /// 管道
        /// </summary>
        private readonly Pipe _pipe;

        /// <summary>
        /// 接收数据循环任务
        /// </summary>
        private Task RecivedDataLoopTask;

        /// <summary>
        /// 处理数据循环任务
        /// </summary>
        private Task ProcessDataLoopTask;

        /// <summary>
        /// 接收数据循环任务的取消令牌源
        /// </summary>
        private CancellationTokenSource CanelLoopTaskToken { get; set; }

        /// <summary>
        /// 发送数据信号量
        /// </summary>
        private SemaphoreSlim SendSlim { get; set; }

        ///<inheritdoc/>
        public bool IsConnected => Client != null && Client.Connected;

        ///<inheritdoc/>
        public async Task ConnectAsync()
        {
            try
            {
                if (IsConnected)
                {
                    await Task.CompletedTask.ConfigureAwait(false);
                }
                else
                {
                    SendSlim= SendSlim??new SemaphoreSlim(1, 1);
                    CanelLoopTaskToken = new CancellationTokenSource();
                    IPAddress iP = IPAddress.Parse(_communicationOptions.RemoteIPAddress);
                    Client = new TcpClient();
                    await Client.ConnectAsync(iP, _communicationOptions.Port).ConfigureAwait(false);
                    if (Client.Connected)
                    {
                        Stream = Client.GetStream();
                        StartWriterLoopTask();
                        StartReaderLoopTask();
                    }
                    else
                    {
                        throw new Exception($"Failed to connect to {_communicationOptions.RemoteIPAddress}:{_communicationOptions.Port}");
                    }
                }

            }
            catch
            {
                throw;
            }
        }

        ///<inheritdoc/>
        public async Task DisconnectAsync()
        {
            throw new NotImplementedException();
        }

        private Task StartWriterLoopTask()
        {
            if (RecivedDataLoopTask != null)
            {
                return RecivedDataLoopTask;
            }
            RecivedDataLoopTask = Task.Run(async () =>
            {
                while (!CanelLoopTaskToken.IsCancellationRequested)
                {
                    //读取字节流的数据并写入Writer
                    if (Stream != null)
                    { 
                       await Writer.WriteAsync(Stream, CanelLoopTaskToken.Token).GetAwaiter().GetResult();
                    }
                    await Task.Delay(1, CanelLoopTaskToken.Token);
                }

            },CanelLoopTaskToken.Token);

            return RecivedDataLoopTask;
        }

        private Task StartReaderLoopTask()
        {
            if (ProcessDataLoopTask != null)
            {
                return ProcessDataLoopTask;
            }
            ProcessDataLoopTask = Task.Run(async() =>
            {
                while (!CanelLoopTaskToken.IsCancellationRequested)
                {
                    var readRes= await Reader.ReadAsync(CanelLoopTaskToken.Token);
                    if (readRes.IsCompleted)
                    {
                        //解析数据
                        var  data.Buffer;
                        //路由消息
                    }
                }

            }, CanelLoopTaskToken.Token);

            return ProcessDataLoopTask;
        }

        ///<inheritdoc/>
        public async Task SendAsync(IHSMSMessage message)
        {
            try
            {
                await SendSlim.WaitAsync();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SendSlim.Release();
            }
        }

        ///<inheritdoc/>
        public async Task<IHSMSMessage> SendWaitReplyAsync(IHSMSMessage message)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
