using NGemToolKit.MessageRouter;
using NGemToolKit.Protocol.E30;
using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NGemToolKit.Events
{
    [HSMSMessageRouterAttr(1, 2)]
    internal sealed class S1F2Hander : EventBusHandleBase<S1F1Message>
    {
        public override Task Handle(S1F1Message message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
