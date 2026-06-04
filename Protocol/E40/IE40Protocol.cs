using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E40
{
    /// <summary>
    /// SEMI E40协议  管理PRJob
    /// </summary>
    public interface IE40Protocol
    {
        /// <summary>
        /// Host下发PJCommand
        /// </summary>
        //Func<PRJobCommandArrribute, Tuple<bool, List<ErrorReport>>> PJobCmdReqFunc { get; set; }

        /// <summary>
        /// 创建PJob
        /// </summary>
        Action<ProcessJobAttribute> CreatePJob { get; set; }

        /// <summary>
        /// 创建PJob
        /// </summary>
        Action<PRJobMultiAttribute> CreateMultiPJob { get; set; }

        /// <summary>
        /// 设置PJob的StartMethod 手动还是自动
        /// </summary>
        //Func<PRJobSetStartMethodAttribute, Tuple<bool, List<ErrorReport>>> PJobSetStartMethodReqFunc { get; set; }

        /// <summary>
        /// 设置PJob的Recipe变量属性
        /// </summary>
        //Func<PRJobSetRecipeVariableAttribute, Tuple<bool, List<ErrorReport>>> PJobSetRecipeVariableReqFunc { get; set; }

        /// <summary>
        /// 设置PJob的Carrier执行顺序
        /// </summary>
        //Func<List<ProcessJobAttribute>, Tuple<bool, List<ErrorReport>>> PJobSetMaterialOrderReqFunc { get; set; }

        /// <summary>
        /// PJState改变事件
        /// </summary>
        Action<ProcessJobAttribute, EnumProcessJobState, EnumProcessJobState> PJStateChange { get; set; }

        /// <summary>
        /// 删除PJob事件
        /// </summary>
        Action<ProcessJobAttribute> DeletePJob { get; set; }

        /// <summary>
        /// PJob队列改变事件
        /// </summary>
        Action<ConcurrentQueue<ProcessJobAttribute>> PJQueueChange { get; set; }
    }
}
