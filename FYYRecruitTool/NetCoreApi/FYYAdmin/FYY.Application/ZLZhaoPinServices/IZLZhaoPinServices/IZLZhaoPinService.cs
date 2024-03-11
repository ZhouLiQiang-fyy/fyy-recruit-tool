using FYY.Common.LifeCycleInterface;
using FYY.Model.ZLZhaoPinModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Service.ZLZhaoPinServices.IZLZhaoPinServices
{
    /// <summary>
    /// 智联招聘服务层接口
    /// </summary>
    public interface IZLZhaoPinService : ITransientDependency
    {
        /// <summary>
        /// 校验应聘者信息是否存在
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public string CheckCandidateInfoIsExist(T_ZLZP_UserBaseInfo userBaseInfo);

        /// <summary>
        /// 新增或编辑应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public Task<int> AddOrEditCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo);
    }
}
