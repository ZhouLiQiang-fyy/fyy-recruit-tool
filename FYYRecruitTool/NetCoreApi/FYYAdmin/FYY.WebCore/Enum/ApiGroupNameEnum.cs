using FYY.WebCore.Attributes.SwaggerGroupAttribute;

namespace FYY.WebCore.Enum
{
    /// <summary>
    /// Swagger分组枚举值，按需新增，先后代表分组的顺序
    /// </summary>
    public enum ApiGroupNameEnum
    {
        /// <summary>
        /// 系统管理
        /// </summary>
        [ApiGroupInfo(Title = "系统管理", Description = "系统管理相关接口", Version = "v1")]
        Sys,

        /// <summary>
        /// 测试
        /// </summary>
        [ApiGroupInfo(Title = "测试", Description = "测试相关接口", Version = "v1")]
        Test,

        /// <summary>
        /// 招聘
        /// </summary>
        [ApiGroupInfo(Title = "招聘", Description = "招聘相关接口", Version = "v1")]
        ZhaoPin,
    }
}
