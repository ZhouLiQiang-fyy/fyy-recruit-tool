using FYY.Model.ZLZhaoPinModels;
using FYY.Repository.ZLZhaoPinRepositories.IZLZhaoPinRepositories;
using FYY.Service.ZLZhaoPinServices.IZLZhaoPinServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Service.ZLZhaoPinServices
{
    /// <summary>
    /// 智联招聘服务层
    /// </summary>
    public class ZLZhaoPinService : IZLZhaoPinService
    {
        IZLZhaoPinRepository zLZhaoPinRepository;
        public ZLZhaoPinService(IZLZhaoPinRepository zLZhaoPinRepository)
        {
            this.zLZhaoPinRepository = zLZhaoPinRepository;
        }

        /// <summary>
        /// 新增或编辑应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public async Task<int> AddOrEditCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo)
        {
            int num = 0;

            string userBaseInfoId = zLZhaoPinRepository.CheckCandidateInfoIsExist(userBaseInfo);
            if (string.IsNullOrEmpty(userBaseInfoId))
            {
                //不存在则插入
                num = await zLZhaoPinRepository.AddCandidateInfo(userBaseInfo);
            }
            else
            {
                //存在则更新
                userBaseInfo.Id = userBaseInfoId;
                num = await zLZhaoPinRepository.EditCandidateInfo(userBaseInfo);
            }

            return num;
        }

        /// <summary>
        /// 校验应聘者信息是否存在
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public string CheckCandidateInfoIsExist(T_ZLZP_UserBaseInfo userBaseInfo)
        {
            return zLZhaoPinRepository.CheckCandidateInfoIsExist(userBaseInfo);
        }
    }
}
