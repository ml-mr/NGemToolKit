using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E94
{
    /// <summary>
    /// CJob属性 SEMI E94
    /// </summary>
    public class ControlJobAttribute
    {
        /// <summary>
        /// CJob唯一标识
        /// </summary>
        public string CJobID { get; set; }

        /// <summary>
        /// CJob类型
        /// </summary>
        public string ObjType { get; }

        /// <summary>
        /// 当前正在执行的PJob集合
        /// </summary>
        public List<string> CurrentPJob { get; set; }

        /// <summary>
        /// Carrier集合
        /// </summary>
        public List<string> CarrierInputSpec { get; set; }

        /// <summary>
        /// 暂停事件集合
        /// </summary>
        public List<uint> PauseEvent { get; set; }

        /// <summary>
        /// CJob执行策略
        /// </summary>
        public EnumProcessOrder ProcessOrderMgmt { get; set; }

        /// <summary>
        /// start方式 自动还是手动
        /// </summary>
        public EnumProcessStart StartMethod { get; set; }

        /// <summary>
        /// 执行CJob期间 需要进行的数据搜集计划
        /// </summary>
        public string DataCollectionPlan { get; internal set; }

        public List<MtrlOutStruct> MtrlOutByStatus { get; set; }

        /// <summary>
        /// CJ当前状态
        /// </summary>
        public EnumControlJobState CJState { get; set; }
        /// <summary>
        /// CJ上一次状态
        /// </summary>
        internal EnumControlJobState CJPrevState { get; set; }

        public List<MtrlOutSpec> MtrlOutSpec { get; set; }

        /// <summary>
        /// Pjobid
        /// </summary>
        public List<ProcessingCtrlSpec> ProcessingCtrlSpec { get; set; }

        public ControlJobAttribute()
        {
            CurrentPJob = new List<string>();
            CarrierInputSpec = new List<string>();
            MtrlOutSpec = new List<MtrlOutSpec>();
            StartMethod = EnumProcessStart.Auto;
            PauseEvent = new List<uint>();
            MtrlOutByStatus = new List<MtrlOutStruct>();
            ProcessingCtrlSpec = new List<ProcessingCtrlSpec>();
            ObjType = "ControlJob";
            CJState = EnumControlJobState.NoState;
            CJPrevState = EnumControlJobState.NoState;
            DataCollectionPlan = "";
            ProcessOrderMgmt = EnumProcessOrder.LIST;
        }
    }
    public class ControlRule
    {
        public string RuleName { get; set; }

        public string RuleValue { get; set; }

        public ControlRule()
        {

        }
    }
    /// <summary>
    /// 标准中有这个属性，但是具体怎么使用，需要和客户确认
    /// </summary>
    public class MtrlOutStruct
    {
        EnumMaterialStatus Status { get; set; }

        string SubID { get; set; }
        public MtrlOutStruct()
        {
        }
    }
    /// <summary>
    /// 标准中有这个属性，但是具体怎么使用，需要和客户确认
    /// </summary>
    public class MtrlOutSpec
    {

        public MapStruct SourceMap { get; set; }
        public MapStruct DestinationMap { get; set; }
        public MtrlOutSpec()
        {

        }
    }
    /// <summary>
    /// 标准中有这个属性，但是具体怎么使用，需要和客户确认
    /// </summary>
    public class MapStruct
    {
        /// <summary>
        /// Carrier ID
        /// </summary>
        public string CarrierID { get; set; }
        /// <summary>
        /// Wafer ID 集合
        /// </summary>
        public List<string> SubID { get; set; }
        public MapStruct()
        {
            SubID = new List<string>();
        }
    }
    /// <summary>
    /// PJob列表
    /// </summary>
    public class ProcessingCtrlSpec
    {
        /// <summary>
        /// PJobID
        /// </summary>
        public string PJobId { get; set; }

        /// <summary>
        /// 标准中有这个属性，但是具体怎么使用，需要和客户确认
        /// </summary>
        public List<ControlRule> ControlRule { get; set; }

        /// <summary>
        /// 标准中有这个属性，但是具体怎么使用，需要和客户确认
        /// </summary>
        public EnumMaterialStatus? OutputRule { get; set; }
        public ProcessingCtrlSpec()
        {
            OutputRule = EnumMaterialStatus.Good;
            ControlRule = new List<ControlRule>();
        }

    }
    /// <summary>
    /// CJob命令参数
    /// </summary>
    public class ControlJobCommandPara
    {

        public string CJobID { get; set; }

        public EnumControlJobCommand CJobCmd { get; set; }

        public string CJobName { get; set; }

        public string CJobValue { get; set; }
        public ControlJobCommandPara()
        {

        }
    }
}
