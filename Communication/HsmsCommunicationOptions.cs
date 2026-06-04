using NGemToolKit.Communication.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NGemToolKit.Communication
{
    /// <summary>
    /// 通信选项
    /// </summary>
    public sealed  class HsmsCommunicationOptions
    {
        public HsmsCommunicationOptions()
        {
        
        }

        /// <summary>
        /// 一次通信事务的超时时间
        /// </summary>
        public byte T3Timeout { get; set; } = 45;

        public byte T5Timeout { get; set; } = 10;
        public byte T6Timeout { get; set; } = 5;
        public byte T7Timeout { get; set; } = 10;
        public byte T8Timeout { get; set; } = 5;

        /// <summary>
        /// 心跳包时间
        /// </summary>
        public byte LinktestTime { get; set; } = 60;

        /// <summary>
        /// 连接模式，作为服务端还是客户端
        /// 默认为客户端
        /// </summary>
        public ConnectMode ConnectOption { get; set; }= ConnectMode.Active;

        /// <summary>
        /// 作为客户端时远程的IP
        /// </summary>
        public string RemoteIPAddress { get; set; }

        /// <summary>
        /// 作为服务端时本地的IP
        /// </summary>
        public string LocalIPAddress { get; set; }

        /// <summary>
        /// 是否开启Log记录，默认开启
        /// </summary>
        public bool IsEnableLog { get; set; } = true;

        /// <summary>
        /// 日志目录，默认在程序集的根目录
        /// </summary>
        public string LogDir { get; set; }=Assembly.GetExecutingAssembly().Location;

        /// <summary>
        /// 端口
        /// </summary>
        public int Port { get; set; }
    }
}
