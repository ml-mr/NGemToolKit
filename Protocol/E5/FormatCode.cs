using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 数据格式，枚举对应的整数位SEMI E5标准中定义的Format Code
    /// </summary>
    public enum FormatCode
    {
        [Description("L")]
        List = 0,

        [Description("B")]
        Binary = 8,

        [Description("Boolean")]
        Boolean = 9,

        [Description("A")]
        Ascii = 16,

        [Description("JIS8")]
        JIS8 = 17,

        [Description("Char")]
        MC = 18,

        [Description("I8")]
        [XmlEnum(Name = "I8")]
        I8 = 24,

        [Description("I1")]
        I1 = 25,

        [Description("I2")]
        I2 = 26,

        [Description("I4")]
        I4 = 28,

        [Description("F8")]
        F8 = 32,

        [Description("F4")]
        F4 = 36,

        [Description("U8")]
        U8 = 40,

        [Description("U1")]
        U1 = 41,

        [Description("U2")]
        U2 = 42,

        [Description("U4")]
        U4 = 44,
    }
}
