using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 多字符编码类型
    /// </summary>
    public enum MutliCharCodeType:ushort
    {
        None = 0,

        Unicode = 1,
          
        UTF8 = 2,

        Ascii = 3,
    }
}
