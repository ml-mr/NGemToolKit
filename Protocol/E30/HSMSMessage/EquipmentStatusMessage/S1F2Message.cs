using NGemToolKit.Protocol.E37;
using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E30
{
    /// <summary>
    /// OnLine Data:回复在线消息
    /// </summary>
    internal sealed class S1F2Message : DataMessage
    {
        public S1F2Message( ushort deviceID, uint systemBytes,string MDLN,string SoftRev) : base(1, 2, false, deviceID, systemBytes)
        {
            InitItem(MDLN, SoftRev);
        }

        private void InitItem(string MDLN, string SoftRev)
        {
            ListItem item = new ListItem();
            item.AddItem(new AsciiItem(MDLN));
            item.AddItem(new AsciiItem(SoftRev));

           
            Item = item;
        }
    }
}
