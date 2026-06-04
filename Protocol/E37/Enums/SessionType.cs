using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// <summary>
    /// 消息类型
    /// </summary>
    public enum SessionType : byte
    {
        /// <summary>
        /// 数据消息
        /// </summary>
        DataMessage = 0,

        /// <summary>
        /// 请求建立HSMS通信
        /// </summary>
        SelectReq = 1,

        /// <summary>
        /// 请求建立HSMS通信的回复
        /// </summary>
        SelectRsp = 2,

        /// <summary>
        /// 请求断开HSMS通信
        /// </summary>
        DeselectReq = 3,

        /// <summary>
        /// 请求断开HSMS通信的回复
        /// </summary>
        DeselectRsp = 4,

        /// <summary>
        /// 链接请求：在Connect状态时，即刚建立TCP/IP连接时
        /// </summary>
        LinkTestReq = 5,

        /// <summary>
        /// 链接请求回复
        /// </summary>
        LinkTestRsp = 6,

        /// <summary>
        /// 拒绝请求
        /// </summary>
        RejectReq = 7,

        /// <summary>
        /// 断开通信请求：当状态在Select时，请求方可直接发送该消息后直接进入NotSelect状态并且不需要等待回复
        /// </summary>
        SeperateReq = 9,
    }
}
