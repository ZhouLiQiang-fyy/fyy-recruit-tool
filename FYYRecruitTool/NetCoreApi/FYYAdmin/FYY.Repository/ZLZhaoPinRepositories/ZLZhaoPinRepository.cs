using FYY.Model.ZLZhaoPinModels;
using FYY.Repository.ZLZhaoPinRepositories.IZLZhaoPinRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Repository.ZLZhaoPinRepositories
{
    /// <summary>
    /// 智联招聘仓储层
    /// </summary>
    public class ZLZhaoPinRepository : BaseRepository<T_ZLZP_UserBaseInfo>, IZLZhaoPinRepository
    {
        /// <summary>
        /// 校验应聘者信息是否存在，如果找到则返回ID
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public string CheckCandidateInfoIsExist(T_ZLZP_UserBaseInfo userBaseInfo)
        {
            string userBaseInfoId = string.Empty;

            //毕业学校
            List<string> schools = userBaseInfo.EducationExperiences.Select(d => d.SchoolOfGraduation).ToList();

            //前公司
            List<string> company = userBaseInfo.WorkExperiences.Select(d => d.Company).ToList();

            T_ZLZP_UserBaseInfo userInfo = Context.Queryable<T_ZLZP_UserBaseInfo>()
                .LeftJoin<T_ZLZP_EducationExperience>((a, b) => a.Id == b.UserID)
                .LeftJoin<T_ZLZP_WorkExperience>((a, b, c) => a.Id == c.UserID)
                .WhereIF(!string.IsNullOrEmpty(userBaseInfo.Name), (a, b, c) => a.Name == userBaseInfo.Name || a.Name.Substring(0, 1) == userBaseInfo.Name.Substring(0, 1))
                .WhereIF(!string.IsNullOrEmpty(userBaseInfo.Sex), (a, b, c) => a.Sex == userBaseInfo.Sex)
                .WhereIF(!string.IsNullOrEmpty(userBaseInfo.Birth), (a, b, c) => a.Birth == userBaseInfo.Birth)
                .WhereIF(!string.IsNullOrEmpty(userBaseInfo.Education), (a, b, c) => a.Education == userBaseInfo.Education)
                .WhereIF(!string.IsNullOrEmpty(userBaseInfo.CensusRegister), (a, b, c) => a.CensusRegister == userBaseInfo.CensusRegister)
                .WhereIF(schools.Count() > 0, (a, b, c) => schools.Contains(b.SchoolOfGraduation))
                .WhereIF(company.Count() > 0, (a, b, c) => company.Contains(c.Company))
                .OrderBy((a, b, c) => a.CreateTime, SqlSugar.OrderByType.Desc)
                .First();

            if (userInfo != null)
            {
                userBaseInfoId = userInfo.Id;
            }

            return userBaseInfoId;
        }

        /// <summary>
        /// 新增应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public async Task<int> AddCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo)
        {
            userBaseInfo.Id = Guid.NewGuid().ToString("N");
            userBaseInfo.CreateTime = DateTime.Now;
            int num = await Context.Insertable<T_ZLZP_UserBaseInfo>(userBaseInfo).ExecuteCommandAsync();

            foreach (T_ZLZP_WorkExpectation workExpectation in userBaseInfo.WorkExpectations)
            {
                workExpectation.Id = Guid.NewGuid().ToString("N");
                workExpectation.UserID = userBaseInfo.Id;

                await Context.Insertable<T_ZLZP_WorkExpectation>(workExpectation).ExecuteCommandAsync();
            }

            foreach (T_ZLZP_EducationExperience educationExperience in userBaseInfo.EducationExperiences)
            {
                educationExperience.Id = Guid.NewGuid().ToString("N");
                educationExperience.UserID = userBaseInfo.Id;

                await Context.Insertable<T_ZLZP_EducationExperience>(educationExperience).ExecuteCommandAsync();
            }

            foreach (T_ZLZP_WorkExperience workExperience in userBaseInfo.WorkExperiences)
            {
                workExperience.Id = Guid.NewGuid().ToString("N");
                workExperience.UserID = userBaseInfo.Id;

                await Context.Insertable<T_ZLZP_WorkExperience>(workExperience).ExecuteCommandAsync();
            }

            return num;
        }

        /// <summary>
        /// 更新应聘者信息
        /// </summary>
        /// <param name="userBaseInfo"></param>
        /// <returns></returns>
        public async Task<int> EditCandidateInfo(T_ZLZP_UserBaseInfo userBaseInfo)
        {
            userBaseInfo.UpdateTime = DateTime.Now;
            int num = await Context.Updateable<T_ZLZP_UserBaseInfo>(userBaseInfo).ExecuteCommandAsync();

            foreach (T_ZLZP_WorkExpectation workExpectation in userBaseInfo.WorkExpectations)
            {
                workExpectation.UserID = userBaseInfo.Id;

                await Context.Updateable<T_ZLZP_WorkExpectation>(workExpectation)
                    .Where(d => d.UserID == workExpectation.UserID && d.DesiredPosition == workExpectation.DesiredPosition)
                    .ExecuteCommandAsync();
            }

            foreach (T_ZLZP_EducationExperience educationExperience in userBaseInfo.EducationExperiences)
            {
                educationExperience.UserID = userBaseInfo.Id;

                await Context.Updateable<T_ZLZP_EducationExperience>(educationExperience)
                    .Where(d => d.UserID == educationExperience.UserID && d.SchoolOfGraduation == educationExperience.SchoolOfGraduation)
                    .ExecuteCommandAsync();
            }

            foreach (T_ZLZP_WorkExperience workExperience in userBaseInfo.WorkExperiences)
            {
                workExperience.UserID = userBaseInfo.Id;

                await Context.Updateable<T_ZLZP_WorkExperience>(workExperience)
                    .Where(d => d.UserID == workExperience.UserID && d.Company == workExperience.Company)
                    .ExecuteCommandAsync();
            }

            return 1;
        }
    }
}
