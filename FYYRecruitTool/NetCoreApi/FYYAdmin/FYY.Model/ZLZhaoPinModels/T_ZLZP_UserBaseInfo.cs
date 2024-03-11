using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Model.ZLZhaoPinModels
{
    /// <summary>
    /// 智联招聘-应聘者基础信息
    /// </summary>
    [SugarTable("T_ZLZP_UserBaseInfo", "智联招聘-应聘者基础信息")]
    [Tenant(0)]
    public class T_ZLZP_UserBaseInfo
    {
        /// <summary>
        /// 主键 
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
        public string Id { get; set; }
        /// <summary>
        /// 姓名 
        ///</summary>
        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }
        /// <summary>
        /// 性别 
        ///</summary>
        [SugarColumn(ColumnName = "Sex")]
        public string Sex { get; set; }
        /// <summary>
        /// 年龄 
        ///</summary>
        [SugarColumn(ColumnName = "Age")]
        public string Age { get; set; }
        /// <summary>
        /// 出生年月 
        ///</summary>
        [SugarColumn(ColumnName = "Birth")]
        public string Birth { get; set; }
        /// <summary>
        /// 工作年限 
        ///</summary>
        [SugarColumn(ColumnName = "YearsOfWorking")]
        public string YearsOfWorking { get; set; }
        /// <summary>
        /// 学历 
        ///</summary>
        [SugarColumn(ColumnName = "Education")]
        public string Education { get; set; }
        /// <summary>
        /// 现居地 
        ///</summary>
        [SugarColumn(ColumnName = "PresentAddress")]
        public string PresentAddress { get; set; }
        /// <summary>
        /// 户籍地 
        ///</summary>
        [SugarColumn(ColumnName = "CensusRegister")]
        public string CensusRegister { get; set; }
        /// <summary>
        /// 政治面貌 
        ///</summary>
        [SugarColumn(ColumnName = "PoliticsStatus")]
        public string PoliticsStatus { get; set; }
        /// <summary>
        /// 求职状态 
        ///</summary>
        [SugarColumn(ColumnName = "StatusOfJobSeeking")]
        public string StatusOfJobSeeking { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "CreateTime")]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        [SugarColumn(ColumnName = "CreateUser")]
        public string CreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(ColumnName = "UpdateTime")]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        [SugarColumn(ColumnName = "UpdateUser")]
        public string UpdateUser { get; set; }

        /// <summary>
        /// 求职期望
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(T_ZLZP_WorkExpectation.UserID), nameof(Id))]
        public List<T_ZLZP_WorkExpectation> WorkExpectations { get; set; }

        /// <summary>
        /// 教育经历
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(T_ZLZP_EducationExperience.UserID), nameof(Id))]
        public List<T_ZLZP_EducationExperience> EducationExperiences { get; set; }

        /// <summary>
        /// 工作经历
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(T_ZLZP_WorkExperience.UserID), nameof(Id))]
        public List<T_ZLZP_WorkExperience> WorkExperiences { get; set; }
    }
}
