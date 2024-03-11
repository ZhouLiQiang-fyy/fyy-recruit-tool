using FYY.WebCore.APP;
using FYY.WebCore.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using NLog.Fluent;
using SqlSugar;
using SqlSugar.IOC;
using System.Diagnostics;
using System.Reflection;

namespace FYY.WebCore.SqlSugar
{
    /// <summary>
    /// SqlSugar启动设置
    /// </summary>
    public static class SqlSugarSetup
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// 初始化DB
        /// </summary>
        /// <param name="services"></param>
        public static void AddDbByIoc(this IServiceCollection services)
        {
            ServiceProvider provider = services.BuildServiceProvider();
            IConfiguration configuration = provider.GetRequiredService<IConfiguration>();
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(IConfiguration));
            }

            provider.Dispose();

            OptionsSetting options = App.OptionsSetting;
            List<DbConfigs> dbConfigs = options.DbConfigs;

            //IOC配置
            List<IocConfig> iocConfigList = new List<IocConfig>();
            foreach (var dbConfig in dbConfigs)
            {
                iocConfigList.Add(new IocConfig()
                {
                    ConnectionString = dbConfig.Conn,
                    DbType = (IocDbType)dbConfig.DbType,
                    ConfigId = dbConfig.ConfigId,
                    IsAutoCloseConnection = dbConfig.IsAutoCloseConnection
                });
            }

            SugarIocServices.AddSqlSugar(iocConfigList);
            foreach (var iocConfig in iocConfigList)
            {
                SugarIocServices.ConfigurationSugar(db =>
                {
                    //数据库AOP设置
                    SetSugarAop(db, iocConfig.ConfigId);
                });
            }
        }

        /// <summary>
        /// 数据库AOP设置
        /// </summary>
        /// <param name="db"></param>
        /// <param name="configId"></param>
        private static void SetSugarAop(SqlSugarClient db, string configId)
        {
            SqlSugarProvider dbClient = db.GetConnection(configId);

            //是否输出DB日志
            bool showDbLog = AppSettings.Get<bool>("ShowDbLog");

            dbClient.Aop.OnLogExecuting = (sql, pars) =>
            {
                if (showDbLog)
                {
                    string log = $"【DB{configId} SQL】{UtilMethods.GetSqlString(dbClient.CurrentConnectionConfig.DbType, sql, pars)}\r\n";
                    if (db.SugarActionType == SugarActionType.Query)
                    {
                        logger.Info(log);
                    }
                    else if (db.SugarActionType == SugarActionType.Update || db.SugarActionType == SugarActionType.Insert)
                    {
                        logger.Warn(log);
                    }
                    else if (db.SugarActionType == SugarActionType.Delete)
                    {
                        logger.Error(log);
                    }
                    else
                    {
                        logger.Info(log);
                    }
                }
            };

            dbClient.Aop.OnError = (ex) =>
            {
                string sql = $"【DB{configId} 错误SQL】" + UtilMethods.GetSqlString(dbClient.CurrentConnectionConfig.DbType, ex.Sql, (SugarParameter[])ex.Parametres) + "\r\n";
                logger.Error(ex, $"{sql}\r\n{ex.Message}\r\n{ex.StackTrace}");
            };

            dbClient.Aop.DataExecuting = (oldValue, entiyInfo) =>
            {

            };

            //差异日志功能
            dbClient.Aop.OnDiffLogEvent = it =>
            {
                
            };

            dbClient.CurrentConnectionConfig.MoreSettings = new ConnMoreSettings()
            {
                PgSqlIsAutoToLower = false,//PgSql不转小写
                PgSqlIsAutoToLowerCodeFirst = false,
                IsAutoRemoveDataCache = true
            };

            dbClient.CurrentConnectionConfig.ConfigureExternalServices = new ConfigureExternalServices()
            {
                //处理列名
                EntityService = (c, p) =>
                {
                    //支持string?和string  
                    if (p.IsPrimarykey == false && new NullabilityInfoContext()
                            .Create(c).WriteState is NullabilityState.Nullable)
                    {
                        p.IsNullable = true;
                    }

                    if (dbClient.CurrentConnectionConfig.DbType == DbType.MySql && p.DataType == "varchar(max)")
                    {
                        p.DataType = "longtext";
                    }
                }
            };
        }
    }
}
