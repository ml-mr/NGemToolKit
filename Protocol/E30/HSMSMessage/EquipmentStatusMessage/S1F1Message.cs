using NGemToolKit.Protocol.E37;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E30
{
    /// <summary>
    /// Are you There Request：询问是否在线
    /// </summary>
    internal sealed class S1F1Message : DataMessage
    {
        public S1F1Message( ushort deviceID, uint systemBytes) : base(1, 1, true, deviceID, systemBytes)
        {
            Item = null;
        }
    }
}
