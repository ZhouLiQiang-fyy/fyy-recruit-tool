using FYY.WebCore.APP;
using FYY.WebCore.Filters;
using FYY.WebCore.LifeCycle;
using FYY.WebCore.Middleware;
using FYY.WebCore.Model;
using FYY.WebCore.SqlSugar;
using FYY.WebCore.Swagger;
using FYY.WebCore.Extensions;
using NLog.Web;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace FYY.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //NLog注入
            builder.Host.UseNLog();

            // Add services to the container.
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    //解决WebApi返回的data中，中文内容被编码。例如：ID键->ID\u952E
                    options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
                    //忽略循环引用
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    //成员字段序列化
                    options.JsonSerializerOptions.IncludeFields = true;
                    //允许注释
                    options.JsonSerializerOptions.ReadCommentHandling = JsonCommentHandling.Skip;
                    //忽略所有默认值属性
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                    //允许尾随逗号
                    options.JsonSerializerOptions.AllowTrailingCommas = true;
                    //不区分大小写
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    //不将首字母小写
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });

            //Swagger注入
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerConfig();

            //注册上下文：AOP里面可以获取IOC对象
            builder.Services.AddHttpContextAccessor();

            // 跨域配置
            builder.Services.AddCors(builder.Configuration);

            //绑定整个对象到Model上
            builder.Services.Configure<OptionsSetting>(builder.Configuration);

            //生命周期注入
            builder.Services.AddLieCycleService();

            builder.Services.AddMvc(options =>
            {
                //添加全局Action拦截器
                options.Filters.Add(typeof(GlobalActionFilter));
            });

            AppSettings.Configuration = builder.Configuration;

            /*-----------------------------------------------*/
            var app = builder.Build();

            InternalApp.ServiceProvider = app.Services;
            InternalApp.Configuration = builder.Configuration;
            InternalApp.WebHostEnvironment = app.Environment;

            //SqlSugar注入，初始化DB
            builder.Services.AddDbByIoc();

            //使用全局异常中间件
            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseRouting();

            app.UseCors("Any");

            app.UseSwagger();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            //开启缓存
            app.UseResponseCaching();

            app.MapControllers();

            app.Run();
        }
    }
}
