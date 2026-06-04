using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E40
{
    public class PRJobMultiAttribute
    {
        /// <summary>
        /// 载具类型，默认是Carrier
        /// </summary>
        public EnumPRMtlType PRMtlType { get; set; }

        /// <summary>
        /// Obj类型
        /// </summary>
        public string ObjType { get; }

        public List<ProcessJobAttribute> PRJobMultiSpecs { get; set; }

        public PRJobMultiAttribute()
        {
            PRJobMultiSpecs = new List<ProcessJobAttribute>();
            ObjType = "ProcessJob";
            PRMtlType = EnumPRMtlType.Carrier;
        }
    }
    public class PJobDuplicateAttribute
    {
        /// <summary>
        /// 载具类型，默认是Carrier
        /// </summary>
        public EnumPRMtlType PRMtlType { get; internal set; } = EnumPRMtlType.Carrier;

        /// <summary>
        /// Obj类型
        /// </summary>
        public string ObjType { get; }
        /// <summary>
        /// Recipe名称
        /// </summary>
        public string RecipeID { get; internal set; }

        /// <summary>
        /// Recipe属性
        /// </summary>
        public List<RecipeVariable> RecipeVarList { get; internal set; }

        /// <summary>
        /// ProcessStart 执行方式，默认自动
        /// </summary>
        public EnumProcessStart PRProcessStart { get; internal set; } = EnumProcessStart.Auto;

        /// <summary>
        /// 执行Job过程中暂停事件集合
        /// </summary>
        public List<uint> PauseEvent { get; internal set; }

        /// <summary>
        /// PJobID和Carrier字典
        /// </summary>
        public Dictionary<string, List<PRMtlName>> PRJobDupSpec { get; internal set; }

        /// <summary>
        /// Recipe是否带有需要修改的参数 
        /// </summary>
        public EnumPRRecipeMethod PRRecipeMethod { get; internal set; }

        public EnumProcessJobState PJState { get; internal set; }
        internal EnumProcessJobState PJPrevState { get; set; }
        public PJobDuplicateAttribute()
        {
            RecipeVarList = new List<RecipeVariable>();
            PRJobDupSpec = new Dictionary<string, List<PRMtlName>>();
            PauseEvent = new List<uint>();
            ObjType = "ProcessJob";
            PJState = EnumProcessJobState.NoState;
            PJPrevState = EnumProcessJobState.NoState;
        }
    }
    public class ProcessJobAttribute
    {
        /// <summary>
        /// PJob唯一标识
        /// </summary>
        public string PJobID { get; set; }

        /// <summary>
        /// 载具类型，默认是Carrier
        /// </summary>
        public EnumPRMtlType PRMtlType { get; set; }

        /// <summary>
        /// ProcessStart 执行方式，默认自动
        /// </summary>
        public EnumProcessStart PRProcessStart { get; set; }

        /// <summary>
        /// 执行Job过程中暂停事件集合
        /// </summary>
        public List<uint> PauseEvent { get; set; }

        /// <summary>
        /// Carrier集合
        /// </summary>
        public List<PRMtlName> PRMtlNameList { get; set; }

        /// <summary>
        /// Recipe名称
        /// </summary>
        public string RecipeID { get; set; }

        /// <summary>
        /// Recipe属性
        /// </summary>
        public List<RecipeVariable> RecipeVarList { get; set; }

        /// <summary>
        /// Obj类型
        /// </summary>
        public string ObjType { get; }

        /// <summary>
        /// Recipe是否带有需要修改的参数 
        /// </summary>
        public EnumPRRecipeMethod PRRecipeMethod { get; set; }

        public EnumProcessJobState PJState { get; set; }
        public EnumProcessJobState PJPrevState { get; set; }
        public ProcessJobAttribute()
        {
            PRMtlNameList = new List<PRMtlName>();
            RecipeVarList = new List<RecipeVariable>();
            PauseEvent = new List<uint>();
            ObjType = "ProcessJob";
            PJState = EnumProcessJobState.NoState;
            PJPrevState = EnumProcessJobState.NoState;
            PRRecipeMethod = EnumPRRecipeMethod.RecipeOnly;
            PRMtlType = EnumPRMtlType.Carrier;
            PRProcessStart = EnumProcessStart.Auto;
        }
    }
    /// <summary>
    /// Recipe属性
    /// </summary>
    public class RecipeVariable
    {
        /// <summary>
        /// 属性名称
        /// </summary>
        public string RecipeVarName { get; set; }

        /// <summary>
        /// 属性值 
        /// </summary>
        public object RecipeVarValue { get; set; }

        public RecipeVariable()
        {

        }

    }
    /// <summary>
    /// 接收到Host的PJobCmd参数
    /// </summary>
    public class PRJobCommandArrribute
    {

        public string PJobID { get; set; }

        public EnumProcessJobCommand Cmd { get; set; }

        public List<CmdParameter> cmdParameterList { get; set; }

        public PRJobCommandArrribute()
        {
            cmdParameterList = new List<CmdParameter>();
        }
    }
    /// <summary>
    /// 接收到Host的PRJobSetStartMethod参数
    /// </summary>
    public class PRJobSetStartMethodAttribute
    {
        /// <summary>
        /// 开始方式 自动还是手动
        /// </summary>
        public EnumProcessStart processStart { get; set; }

        public List<string> PJobIdList { get; set; }
        public PRJobSetStartMethodAttribute()
        {
            PJobIdList = new List<string>();
        }
    }
    /// <summary>
    /// 接收到PRJobSetRecipeVariable参数
    /// </summary>
    public class PRJobSetRecipeVariableAttribute
    {
        public string PJobID { get; set; }

        public List<RecipeVariable> recipeVariableList { get; set; }

        public PRJobSetRecipeVariableAttribute()
        {
            recipeVariableList = new List<RecipeVariable>();
        }
    }
    /// <summary>
    /// PjobCommand 参数
    /// </summary>
    public class CmdParameter
    {
        public string CmdParmName { get; set; }

        public object CmdParmValue { get; set; }
    }
    /// <summary>
    /// Carrier 参数
    /// </summary>
    public class PRMtlName
    {
        public string CarrierId { get; set; }

        public List<byte> SlotId { get; set; }

        public PRMtlName()
        {
            SlotId = new List<byte>();
        }

    }
    /// <summary>
    /// 删除PJob包含的参数，用于发送给DIAGem
    /// </summary>
    public class PJobDequeueInfo
    {
        /// <summary>
        /// Pjob ID
        /// </summary>
        public List<string> DeQueuePJobIDs { get; set; }
        /// <summary>
        /// 是否执行成功
        /// </summary>
        public bool Ack { get; set; }
        /// <summary>
        /// 如果出错 可以写入错误代码和错误描述
        /// </summary>
       // public List<ErrorReport> ListErrorReports { get; set; }

        public PJobDequeueInfo()
        {
            DeQueuePJobIDs = new List<string>();
            //ListErrorReports = new List<ErrorReport>();
        }
    }
}
