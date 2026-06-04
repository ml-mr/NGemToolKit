using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NGemToolKit.Protocol.E5
{

    /// <summary>
    /// SecsItem接口，表示一个SECS项
    /// </summary>
    public interface ISecsItem
    {
        /// <summary>
        /// Item的格式，枚举对应的整数为SEMI E5标准中定义的Format Code
        /// </summary>
         FormatCode FmtCode { get; }

        /// <summary>
        /// Item的长度，表示Item的值的字节长度，或者当Item为List时，表示子项的数量
        /// </summary>
         int ItemLength { get; }

        /// <summary>
        /// 原始字节数据，表示该Item的原始字节数据
        /// 1、计算出头字节：包含项目代码和项目长度
        /// 2、项目长度字节数组：根据项目长度表示
        ///    ①项目长度为1：用一个字节表示，表示接下来的数据在1-254个字节内
        ///    ②项目长度为2：用两个字节表示，表示接下来的数据在255-64000内
        ///    ③项目长度为3：用三个字节表示， 表示接下来的数据在64001-799000内
        /// 3、数据的字节数组表示
        /// </summary>
        IReadOnlyCollection<byte> GetRawBytes();
    }
}
