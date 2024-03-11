using FYY.Common.Enum;
using FYY.WebCore.Extensions;
using FYY.WebCore.Return;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using NLog;
using System.Text.Json;

namespace FYY.WebCore.Filters
{
    /// <summary>
    /// 全局Action拦截器
    /// </summary>
    public class GlobalActionFilter : ActionFilterAttribute
    {
        public static readonly Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Action请求之前执行
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public override Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string msg = string.Empty;
            //存储从HTTP请求到操作方法的绑定状态，包括验证信息；
            //用来检查模型的状态，如果数据验证失败，可以获取错误信息
            var values = context.ModelState.Values;

            foreach (var item in values)
            {
                foreach (var err in item.Errors)
                {
                    if (!string.IsNullOrEmpty(msg))
                    {
                        msg += " | ";
                    }
                    msg += err.ErrorMessage;
                }
            }

            if (!string.IsNullOrEmpty(msg))
            {
                msg = $"请求参数错误：{msg}";
                logger.Error(msg);
                BaseReturn<object> baseReturn = new BaseReturn<object>() { code = (int)ResultCode.PARAM_ERROR, msg = msg };
                context.Result = new JsonResult(baseReturn)
                {
                    ContentType = "application/json",
                };
            }

            return base.OnActionExecutionAsync(context, next);
        }

        /// <summary>
        /// 在Action的结果执行之前运行
        /// </summary>
        /// <param name="context"></param>
        public void OnResultExecuting(ResultExecutingContext context)
        {
            //对返回结果进行再次封装
        }

        /// <summary>
        /// 在Action的结果执行之后运行
        /// </summary>
        /// <param name="context"></param>
        public override void OnResultExecuted(ResultExecutedContext context)
        {
            //不是控制器返回，则直接退出
            if (context.ActionDescriptor is not ControllerActionDescriptor controllerActionDescriptor) return;

            //获取请求方式
            string method = context.HttpContext.Request.Method.ToUpper();
            //获取当前用户名
            string userName = context.HttpContext.GetUserName() ?? context.HttpContext.Request.Headers["userName"];
            string jsonResult = string.Empty;

            if (context.Result is ContentResult result1 && result1.ContentType == "application/json")
            {
                jsonResult = result1.Content.Replace("\r\n", "").Trim();
            }
            else if (context.Result is JsonResult result2)
            {
                jsonResult = result2.Value?.ToString();
            }
            else if (context.Result is ObjectResult result3)
            {
                jsonResult = JsonSerializer.Serialize(result3.Value);
            }

            //获取控制器名
            string controller = context.RouteData.Values["Controller"].ToString();
            //获取方法名
            string action = context.RouteData.Values["Action"].ToString();

            //打印返回结果
            LogEventInfo ei = new(LogLevel.Info, "GlobalActionFilter", $"返回结果【{jsonResult}】");
            logger.Log(ei);
        }
    }
}
