using FYY.Common.CustomException;
using FYY.Common.Enum;
using FYY.WebCore.Extensions;
using FYY.WebCore.Return;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using NLog;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FYY.WebCore.Middleware
{
    /// <summary>
    /// 全局异常处理中间件
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate next;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        /// <summary>
        /// 异常捕获，必须包含一个Invoke方法
        /// 参考地址：https://www.12519.com/web/193887.html
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                //调用管道执行下一个中间件
                await next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// 处理捕获的异常
        /// </summary>
        /// <param name="context"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            LogLevel logLevel = LogLevel.Error;
            int code = (int)ResultCode.GLOBAL_ERROR;
            string msg = string.Empty;

            if (ex is CustomException customException)//用户自定义异常
            {
                code = customException.Code;
                msg = customException.Msg;
            }
            else if (ex is ArgumentException)//参数异常
            {
                code = (int)ResultCode.PARAM_ERROR;
                msg = ex.Message;
            }
            else//其他被捕获的异常
            {
                code = (int)ResultCode.FAIL;
                msg = $"操作失败：{ex.Message}";
            }

            //Json配置
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            BaseReturn<object> baseReturn = new BaseReturn<object>() { code = code, msg = msg };
            string responseResult = JsonSerializer.Serialize(baseReturn, options);

            LogEventInfo ei = new LogEventInfo(logLevel, "GlobalExceptionMiddleware", msg)
            {
                Exception = ex,
                Message = msg
            };
            ei.Properties["code"] = (int)ResultCode.FAIL;
            ei.Properties["jsonResult"] = responseResult;
            ei.Properties["requestParam"] = context.GetRequestValue(context.Request.Method);
            ei.Properties["user"] = context.GetUserName();

            Logger.Log(ei);

            context.Response.StatusCode = (int)ResultCode.SUCCESS;
            context.Response.ContentType = "text/json;charset=utf-8";
            await context.Response.WriteAsync(responseResult, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// 获取请求端点
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static Endpoint GetEndpoint(HttpContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            return context.Features.Get<IEndpointFeature>()?.Endpoint;
        }
    }
}