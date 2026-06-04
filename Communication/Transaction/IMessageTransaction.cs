using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.Communication
{
    /// <summary>
    /// 消息事务接口
    /// </summary>
    internal interface IMessageTransaction
    {
        Task<bool> StartTransactionAsync(IHSMSMessage message,CancellationToken token);
    }
}
