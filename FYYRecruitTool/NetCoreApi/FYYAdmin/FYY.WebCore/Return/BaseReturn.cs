using FYY.Common.Model;
using System.DirectoryServices.Protocols;

namespace FYY.WebCore.Return
{
    /// <summary>
    /// 接口返回基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseReturn<T>
    {
        /// <summary>
        /// 返回的状态
        /// </summary>
        public int code { get; set; } = (int)ResultCode.Success;

        /// <summary>
        /// 返回的消息，前端提示、异常描述等
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public PageInfo PageInfo { get; set; } = new PageInfo();
    }
}
