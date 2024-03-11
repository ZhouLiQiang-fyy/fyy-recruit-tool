using FYY.Common.Enum;

namespace FYY.Common.CustomException
{
    /// <summary>
    /// 用户自定义异常
    /// </summary>
    public class CustomException : Exception
    {
        /// <summary>
        /// 异常编码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string Msg { get; set; }

        public CustomException(string msg) : base(msg)
        {

        }
        public CustomException(int code, string msg) : base(msg)
        {
            Code = code;
            Msg = msg;
        }

        public CustomException(ResultCode resultCode, string msg) : base(msg)
        {
            Code = (int)resultCode;
            Msg = msg;
        }
    }
}
