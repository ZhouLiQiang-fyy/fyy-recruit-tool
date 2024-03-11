namespace FYY.WebCore.Model
{
    /// <summary>
    /// 获取配置文件实体类
    /// </summary>
    public class OptionsSetting
    {
        /// <summary>
        /// 数据库连接配置
        /// </summary>
        public List<DbConfigs> DbConfigs { get; set; }
    }

    /// <summary>
    /// 数据库连接配置
    /// </summary>
    public class DbConfigs
    {
        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        public string Conn { get; set; }

        /// <summary>
        /// 数据库类型
        /// </summary>
        public int DbType { get; set; }

        /// <summary>
        /// 多租户
        /// </summary>
        public string ConfigId { get; set; }

        /// <summary>
        /// 是否自动关闭连接
        /// </summary>
        public bool IsAutoCloseConnection { get; set; }

        /// <summary>
        /// 代码生成默认连接数据库
        /// </summary>
        public string DbName { get; set; }
    }
}
