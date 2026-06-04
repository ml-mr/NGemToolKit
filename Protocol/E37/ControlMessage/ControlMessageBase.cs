using NGemToolKit.Protocol.E5;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E37
{
    /// <summary>
    /// 控制消息基类
    /// </summary>
    internal abstract class ControlMessageBase:HSMSMessageBase
    {
        protected ControlMessageBase(ushort deviceID, uint systemBytes)
        {
                
        }

        public override byte PType => (byte)PresentationType.SECSII;

        public override ISecsItem SecsItem => null;
    }
}
