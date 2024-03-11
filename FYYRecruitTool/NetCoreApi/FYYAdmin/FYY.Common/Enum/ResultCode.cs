using System.ComponentModel;

namespace FYY.Common.Enum
{
    /// <summary>
    /// 返回结果状态枚举
    /// </summary>
    public enum ResultCode
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        SUCCESS = 200,

        /// <summary>
        /// 错误的请求
        /// </summary>
        [Description("错误的请求")]
        BAD_REQUEST = 400,

        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        DENY = 401,

        /// <summary>
        /// 禁止访问资源
        /// </summary>
        [Description("禁止访问资源")]
        FORBIDDEN = 403,

        /// <summary>
        /// 请求的资源不存在
        /// </summary>
        [Description("请求的资源不存在")]
        NOT_FOUND = 404,

        /// <summary>
        /// 服务器内部错误
        /// </summary>
        [Description("服务器内部错误")]
        GLOBAL_ERROR = 500,

        /// <summary>
        /// 服务器不支持该请求的方法
        /// </summary>
        [Description("服务器不支持该请求的方法")]
        NOT_IMPLEMENTED = 501,

        /// <summary>
        /// 错误的网关
        /// </summary>
        [Description("错误的网关")]
        BAD_GATEWAY = 502,

        /// <summary>
        /// 自定义异常
        /// </summary>
        [Description("自定义异常")]
        CUSTOM_ERROR = 1000,

        /// <summary>
        /// 操作失败
        /// </summary>
        [Description("操作失败")]
        FAIL = 1001,

        /// <summary>
        /// 没有数据
        /// </summary>
        [Description("没有数据")]
        NO_DATA = 1002,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        PARAM_ERROR = 1003,

        /// <summary>
        /// 验证码错误
        /// </summary>
        [Description("验证码错误")]
        CAPTCHA_ERROR = 1004,

        /// <summary>
        /// 登录错误
        /// </summary>
        [Description("登录错误")]
        LOGIN_ERROR = 1005,

        /// <summary>
        /// 非法请求
        /// </summary>
        [Description("非法请求")]
        INVALID_REQUEST = 1006,

        /// <summary>
        /// 授权失败
        /// </summary>
        [Description("授权失败")]
        OAUTH_FAIL = 1007
    }
}
