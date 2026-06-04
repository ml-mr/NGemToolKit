using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace NGemToolKit.Protocol.E30
{
    /// <summary>
    /// 设备报警类别
    /// </summary>
    public enum AlarmCategory
    {
        [XmlEnum(Name = "NotUsed")]
        NotUsed = 0,

        /// <summary>
        /// 可能对人体危险的情况，Job立即停止
        /// </summary>
        [XmlEnum(Name = "PersonalSafety")]
        PersonalSafety = 1,

        /// <summary>
        /// 可能对设备危险的情况，Job立即停止
        /// </summary>
        [XmlEnum(Name = "EquipmentSafety")]
        EquipmentSafety = 2,

        /// <summary>
        /// 参数变化超出预定义限制，可能损坏产品，Job执行Abort
        /// </summary>
        [XmlEnum(Name = "ParameterControlWarning")]
        ParameterControlWarning = 3,

        /// <summary>
        /// 参数变化超出合理的控制限制 - 可能表示设备故障，Job执行Abort
        /// </summary>
        [XmlEnum(Name = "ParamterControlError")]
        ParamterControlError = 4,

        /// <summary>
        /// 无法恢复的错误,在恢复正常使用设备之前需要采取干预措施。Job执行Abort
        /// </summary>
        [XmlEnum(Name = "IrrecoverableError")]
        IrrecoverableError = 5,

        /// <summary>
        /// 发生意外情况，但操作可以继续，Job继续
        /// </summary>
        [XmlEnum(Name = "EquipmentStatusWarning")]
        EquipmentStatusWarning = 6,

        /// <summary>
        /// 注意标记 - 来自过程程序的信号，表明已经达到特定的步骤，Job继续
        /// </summary>
        [XmlEnum(Name = "AttentionFlags")]
        AttentionFlags = 7,

        /// <summary>
        /// 数据完整性 - 可能导致数据丢失的情况; 通常与Stream 6有关，Job继续
        /// </summary>
        [XmlEnum(Name = "DataIntegories")]
        DataIntegories = 8,
    }
    /// <summary>
    /// 设备上报EAP的操作
    /// </summary>
    public enum AlarmOperation
    {
        [XmlEnum(Name = "Set")]
        [Description("上报EAP,设备当前报警信息")]
        Set = 0,

        [XmlEnum(Name = "Clear")]
        [Description("上报EAP，清除当前报警信息")]
        Clear
    }
}
