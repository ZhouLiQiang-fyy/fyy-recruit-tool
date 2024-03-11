using FYY.Common.LifeCycleInterface;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Text.RegularExpressions;

namespace FYY.WebCore.LifeCycle
{
    /// <summary>
    /// 生命周期注入
    /// </summary>
    public static class LifeCycelSetup
    {
        /// <summary>
        /// 要扫描的程序集名称
        /// </summary>
        private static List<string> matchAssemblies = new List<string>() { "FYY.Application.dll", "FYY.Repository.dll" };

        /// <summary>
        /// 生命周期注入服务
        /// </summary>
        /// <param name="services"></param>
        public static void AddLieCycleService(this IServiceCollection services)
        {
            var baseType = typeof(IDependency);
            //应用程序的基目录路径，dll所在路径
            string path = AppContext.BaseDirectory;
            //查询路径下匹配的dll
            var getFiles = Directory.GetFiles(path).Where(d => Match(d));
            var referencedAssemblies = getFiles.Select(Assembly.LoadFrom).ToList();    

            var types = referencedAssemblies
                .SelectMany(a => a.DefinedTypes)
                .Select(type => type.AsType())
                .Where(x => x != baseType && baseType.IsAssignableFrom(x)).ToList();
            //接口实现类
            var implementTypes = types.Where(x => x.IsClass).ToList();
            //接口
            var interfaceTypes = types.Where(x => x.IsInterface).ToList();
            foreach (var implementType in implementTypes)
            {
                if (typeof(IScopeDependency).IsAssignableFrom(implementType))
                {
                    //注册Scoped生命周期
                    var interfaceType = interfaceTypes.FirstOrDefault(x => x.IsAssignableFrom(implementType));
                    if (interfaceType != null)
                        services.AddScoped(interfaceType, implementType);
                }
                else if (typeof(ISingletonDependency).IsAssignableFrom(implementType))
                {
                    //注册Singleton生命周期
                    var interfaceType = interfaceTypes.FirstOrDefault(x => x.IsAssignableFrom(implementType));
                    if (interfaceType != null)
                        services.AddSingleton(interfaceType, implementType);
                }
                else
                {
                    //注册Transient生命周期
                    var interfaceType = interfaceTypes.FirstOrDefault(x => x.IsAssignableFrom(implementType));
                    if (interfaceType != null)
                        services.AddTransient(interfaceType, implementType);
                }
            }
        }

        /// <summary>
        /// 程序集是否匹配
        /// </summary>
        private static bool Match(string assemblyName)
        {
            assemblyName = Path.GetFileName(assemblyName);

            return matchAssemblies.Contains(assemblyName);
        }
    }
}