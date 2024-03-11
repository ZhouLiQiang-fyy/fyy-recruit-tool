using FYY.WebCore.Attributes.SwaggerGroupAttribute;
using FYY.WebCore.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace FYY.WebCore.Swagger
{
    /// <summary>
    /// Swagger扩展
    /// </summary>
    public static class SwaggerExtension
    {
        /// <summary>
        /// 使用Swagger和UI
        /// </summary>
        /// <param name="app"></param>
        public static void UseSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger(c =>
            {
                c.RouteTemplate = "swagger/{documentName}/swagger.json";
                c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
                {
                    var url = $"{httpReq.Scheme}://{httpReq.Host.Value}";
                    swaggerDoc.Servers =
                        new List<OpenApiServer>
                        {
                            new OpenApiServer
                            {
                                Url = url
                            }
                        };
                });
            });
            app.UseSwaggerUI(c =>
            {
                //遍历ApiGroupNameEnum所有枚举值生成接口文档，Skip(1)是因为Enum第一个FieldInfo是内置的一个Int值
                typeof(ApiGroupNameEnum).GetFields().Skip(1).ToList().ForEach(f =>
                {
                    //获取分组枚举值上的特性
                    var info = f.GetCustomAttributes(typeof(ApiGroupInfoAttribute), false).OfType<ApiGroupInfoAttribute>().FirstOrDefault();
                    c.SwaggerEndpoint($"/swagger/{f.Name}/swagger.json", info != null ? info.Title : f.Name);
                });

                c.SwaggerEndpoint("/swagger/NoGroup/swagger.json", "无分组");

                c.DocExpansion(DocExpansion.None); //修改界面打开时自动折叠
            });
        }

        /// <summary>
        /// 添加Swagger配置
        /// </summary>
        /// <param name="services"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void AddSwaggerConfig(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            services.AddSwaggerGen(c =>
            {
                //遍历ApiGroupNameEnum所有枚举值生成接口文档，Skip(1)是因为Enum第一个FieldInfo是内置的一个Int值
                typeof(ApiGroupNameEnum).GetFields().Skip(1).ToList().ForEach(f =>
                {
                    //获取分组枚举值上的特性
                    var info = f.GetCustomAttributes(typeof(ApiGroupInfoAttribute), false).OfType<ApiGroupInfoAttribute>().FirstOrDefault();
                    c.SwaggerDoc(f.Name, new OpenApiInfo
                    {
                        Title = info?.Title,
                        Version = info?.Version,
                        Description = info?.Description,
                        Contact = new OpenApiContact
                        {
                            Name = "邮箱",
                            Email = "FYY@qq.com"
                        },
                        License = new OpenApiLicense
                        {
                            Name = "Gitee",
                            Url = new Uri("https://gitee.com/zhou-sir-meimei/FYYAdmin")
                        }
                    });
                });

                //没有加特性的分到这个NoGroup上
                c.SwaggerDoc("NoGroup", new OpenApiInfo
                {
                    Title = "无分组",
                    Version = "v1",
                    Description = "无分组的相关接口",
                    Contact = new OpenApiContact
                    {
                        Name = "邮箱",
                        Email = "FYY@qq.com"
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Gitee",
                        Url = new Uri("https://gitee.com/zhou-sir-meimei/FYYAdmin")
                    }
                });

                //读取xml信息
                var baseDir = AppContext.BaseDirectory;
                c.IncludeXmlComments(Path.Combine(baseDir, "FYY.Application.xml"), true);
                c.IncludeXmlComments(Path.Combine(baseDir, "FYY.Repository.xml"), true);
                c.IncludeXmlComments(Path.Combine(baseDir, "FYY.WebCore.xml"), true);
                c.IncludeXmlComments(Path.Combine(baseDir, "FYY.WebApi.xml"), true);

                // 使用反射获取xml文件，并构造出文件的路径
                //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                //var xmlPath = Path.Combine(baseDir, xmlFile);
                // 启用xml注释，该方法第二个参数启用控制器的注释，默认为false.
                //c.IncludeXmlComments(xmlPath, true);

                //需要安装包Swashbuckle.AspNetCore.Filters
                //开启权限小锁 需要在对应的Action上添加[Authorize]才能看到
                c.OperationFilter<AddResponseHeadersFilter>();
                c.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();

                //在header 中添加token，传递到后台
                c.OperationFilter<SecurityRequirementsOperationFilter>();

                c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme,
                    new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "请输入Login接口返回的Token，前置Bearer。示例：Bearer {Token}",
                        Name = "Authorization",//jwt默认的参数名称,
                        Type = SecuritySchemeType.ApiKey, //指定ApiKey
                        BearerFormat = "JWT",//标识承载令牌的格式 该信息主要是出于文档目的
                        Scheme = JwtBearerDefaults.AuthenticationScheme//授权中要使用的HTTP授权方案的名称
                    });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new List<string>()
                    }
                });

                //判断接口归于哪个分组
                c.DocInclusionPredicate((docName, apiDescription) =>
                {
                    if (docName == "NoGroup")
                    {
                        //当分组为NoGroup时，只要没加特性的都属于这个组
                        return string.IsNullOrEmpty(apiDescription.GroupName);
                    }
                    else
                    {
                        return apiDescription.GroupName == docName;
                    }
                });
            });
        }
    }
}
