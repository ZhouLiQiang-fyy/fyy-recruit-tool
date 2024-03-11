using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Model.ZLZhaoPinModels
{
    /// <summary>
    /// 智联招聘-教育经历
    /// </summary>
    [SugarTable("T_ZLZP_EducationExperience", "智联招聘-教育经历")]
    [Tenant(0)]
    public class T_ZLZP_EducationExperience
    {
        /// <summary>
        /// 主键 
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
        public string Id { get; set; }
        /// <summary>
        /// 应聘者ID 
        ///</summary>
        [SugarColumn(ColumnName = "UserID")]
        public string UserID { get; set; }
        /// <summary>
        /// 毕业学校 
        ///</summary>
        [SugarColumn(ColumnName = "SchoolOfGraduation")]
        public string SchoolOfGraduation { get; set; }
        /// <summary>
        /// 专业 
        ///</summary>
        [SugarColumn(ColumnName = "Specialty")]
        public string Specialty { get; set; }
        /// <summary>
        /// 就读时间 
        ///</summary>
        [SugarColumn(ColumnName = "StudyingTime")]
        public string StudyingTime { get; set; }
        /// <summary>
        /// 学历 
        ///</summary>
        [SugarColumn(ColumnName = "Education")]
        public string Education { get; set; }
        /// <summary>
        /// 学制 
        ///</summary>
        [SugarColumn(ColumnName = "EducationSystem")]
        public string EducationSystem { get; set; }
    }
}
