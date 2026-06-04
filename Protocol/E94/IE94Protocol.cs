using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E94
{
    /// <summary>
    /// SEMI E94协议
    /// </summary>
    public interface IE94Protocol
    {
        /// <summary>
        /// Cjob命令
        /// </summary>
        //Func<ControlJobCommandPara, Tuple<bool, ErrorReport>> CJobCmdReqFunc { get; set; }

        /// <summary>
        /// 创建CJob
        /// </summary>
        Action<ControlJobAttribute> CreateCJob { get; set; }

        /// <summary>
        /// CJState改变事件
        /// </summary>
        Action<ControlJobAttribute, EnumControlJobState, EnumControlJobState> CJStateChange { get; set; }

        /// <summary>
        /// 删除CJob事件
        /// </summary>
        Action<ControlJobAttribute> DeleteCJob { get; set; }

        /// <summary>
        /// CJob队列改变事件
        /// </summary>
        Action<ConcurrentQueue<ControlJobAttribute>> CJobQueueChange { get; set; }
    }
}
