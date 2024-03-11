namespace FYY.WebCore.Attributes.SwaggerGroupAttribute
{
    /// <summary>
    /// Swagger分组枚举注释
    /// </summary>
    public class ApiGroupInfoAttribute : Attribute
    {
        /// <summary>
        /// 分组中文标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 分组描述
        /// </summary>
        public string Description { get; set; }
    }
}
