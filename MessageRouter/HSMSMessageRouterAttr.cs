using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.MessageRouter
{
    /// <summary>
    /// HSMS消息特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class HSMSMessageRouterAttr:Attribute
    {
        public HSMSMessageRouterAttr(int stream, int function)
        {
            Stream = stream;
            Function = function;
        }
        public int Stream { get; set; }

        public int Function { get; set; }
    }
}
