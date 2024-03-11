using FYY.Common.LifeCycleInterface;
using FYY.Model.ZLZhaoPinModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Repository.ZLZhaoPinRepositories.IZLZhaoPinRepositories
{
    /// <summary>
    /// 智联招聘仓储层接口
    /// </summary>
    public interface IZLZhaoPinRepository : ITransientDependency
    {
        /// <summary>
        /// 校验应聘者信息是否存在
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public string CheckCandidateInfoIsExist(T_ZLZP_UserBaseInfo userBaseInfo);

        /// <summary>
        /// 新增应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public Task<int> AddCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo);

        /// <summary>
        /// 更新应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public Task<int> EditCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo);
    }
}
