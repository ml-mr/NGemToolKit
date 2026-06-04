using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E87
{
    /// <summary>
    /// SEMI E87协议
    /// </summary>
    public interface IE87Protocol
    {
        /// <summary>
        /// Load Port 状态改变回复事件 主要是Manual/Auto两种状态，和E84相关，由外界调用
        /// </summary>
        //Func<EnumAccessMode, List<byte>, Tuple<EnumCAACK, List<PTNErrorReport>>> PortChangeAccessReqFunc { get; set; }

        /// <summary>
        /// Carrier动作执行回复事件，由外界调用
        /// </summary>
        //Func<CarrierAttribute, Tuple<EnumCAACK, List<ErrorReport>>> CarrierActionReqFunc { get; set; }

        /// <summary>
        /// 取消所有载具出站请求回复事件，由外界调用
        /// </summary>
        //Func<Tuple<EnumCAACK, List<ErrorReport>>> CancelAllCarrierOutReqFunc { get; set; }

        /// <summary>
        /// Port动作执行回复事件，由外界调用
        /// </summary>
        //Func<PortActionArgs, Tuple<EnumCAACK, List<ErrorReport>>> PortActionReqFunc { get; set; }
    }
}
