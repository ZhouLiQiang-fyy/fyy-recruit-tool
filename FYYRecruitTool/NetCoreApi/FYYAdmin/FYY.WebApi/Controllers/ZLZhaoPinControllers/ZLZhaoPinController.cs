using FYY.Model.ZLZhaoPinModels;
using FYY.Service.ZLZhaoPinServices.IZLZhaoPinServices;
using FYY.WebCore.Attributes.SwaggerGroupAttribute;
using FYY.WebCore.Enum;
using FYY.WebCore.Return;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FYY.WebApi.Controllers.ZLZhaoPinControllers
{
    /// <summary>
    /// 智联招聘
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [ApiDescriptionSettings(ApiGroupNameEnum.ZhaoPin)]
    public class ZLZhaoPinController : ControllerBase
    {
        private IZLZhaoPinService zLZhaoPinService;
        public ZLZhaoPinController(IZLZhaoPinService zLZhaoPinService)
        {
            this.zLZhaoPinService = zLZhaoPinService;
        }

        /// <summary>
        /// 新增或编辑应聘者信息
        /// </summary>
        /// <returns></returns>
        [HttpPost("AddOrEditCandidateInfo")]
        public async Task<BaseReturn<bool>> AddOrEditCandidateInfo()
        {
            BaseReturn<bool> baseReturn = new BaseReturn<bool>();

            using var streamReader = new StreamReader(Request.Body);
            var obj = await streamReader.ReadToEndAsync();
            if (string.IsNullOrEmpty(obj))
            {
                baseReturn.Data = false;
                baseReturn.msg = "请求参数为空！";
                return baseReturn;
            }

            T_ZLZP_UserBaseInfo userBaseInfo = JsonConvert.DeserializeObject<T_ZLZP_UserBaseInfo>(obj);

            if (userBaseInfo == null)
            {
                baseReturn.Data = false;
                baseReturn.msg = "请求参数解析后为空！";
                return baseReturn;
            }

            int num = await zLZhaoPinService.AddOrEditCandidateInfo(userBaseInfo);

            baseReturn.Data = num > 0 ? true : false;

            return baseReturn;
        }

        /// <summary>
        /// 校验应聘者信息是否存在
        /// </summary>
        /// <returns></returns>
        [HttpPost("CheckCandidateInfoIsExist")]
        public async Task<BaseReturn<bool>> CheckCandidateInfoIsExist()
        {
            BaseReturn<bool> baseReturn = new BaseReturn<bool>();

            using var streamReader = new StreamReader(Request.Body);
            var obj = await streamReader.ReadToEndAsync();
            if (string.IsNullOrEmpty(obj))
            {
                baseReturn.Data = false;
                baseReturn.msg = "请求参数为空！";
                return baseReturn;
            }

            T_ZLZP_UserBaseInfo userBaseInfo = JsonConvert.DeserializeObject<T_ZLZP_UserBaseInfo>(obj);

            if (userBaseInfo == null)
            {
                baseReturn.Data = false;
                baseReturn.msg = "请求参数解析后为空！";
                return baseReturn;
            }

            string userBaseInfoId = zLZhaoPinService.CheckCandidateInfoIsExist(userBaseInfo);
            if (string.IsNullOrEmpty(userBaseInfoId))
            {
                baseReturn.Data = false;
            }
            else
            {
                baseReturn.Data = true;
            }

            return baseReturn;
        }
    }
}
