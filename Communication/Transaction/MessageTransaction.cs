using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace NGemToolKit.Communication.Transaction
{
    /// <summary>
    /// 消息事务
    /// </summary>
    internal sealed class MessageTransaction:IMessageTransaction
    {

        public MessageTransaction(int timeout, IHSMSAdapter hsmsCommuntictionAdapter)
        {
            Timeout = timeout;
            HsmsCommuntictionAdapter = hsmsCommuntictionAdapter;
        }

        private readonly int Timeout;

        private readonly IHSMSAdapter HsmsCommuntictionAdapter;

        public async Task<bool> StartTransactionAsync(IHSMSMessage message, CancellationToken token)
        {
            var timeoutTask = Task.Delay(Timeout);
            await HsmsCommuntictionAdapter.SendAsync(message);
            return true;
        }
    }
}
