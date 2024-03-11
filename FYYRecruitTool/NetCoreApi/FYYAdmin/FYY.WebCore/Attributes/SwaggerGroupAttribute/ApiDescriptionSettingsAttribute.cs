using FYY.WebCore.Enum;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace FYY.WebCore.Attributes.SwaggerGroupAttribute
{
    /// <summary>
    /// 接口描述设置，用于Swagger分组
    /// </summary>
    public class ApiDescriptionSettingsAttribute : Attribute, IApiDescriptionGroupNameProvider
    {
        public ApiDescriptionSettingsAttribute(ApiGroupNameEnum name)
        {
            GroupName = name.ToString();
        }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; }
    }
}
