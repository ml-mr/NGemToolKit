using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Common
{

    /// <summary>
    /// 数据结果类
    /// </summary>
    public class DataResult
    {
        /// <summary>
        /// 错误信息
        /// </summary>
        public string  ErrorMessage { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public bool ExecuteState { get; set; }
    }

    public class  DataResult<T>: DataResult
    {
        public T Data { get; set; } = default(T);

        public DataResult(T data)
        {
            Data=data;
        }
    }
}
