using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Model.ZLZhaoPinModels
{
    /// <summary>
    /// 智联招聘-工作经历
    /// </summary>
    [SugarTable("T_ZLZP_WorkExperience", "智联招聘-工作经历")]
    [Tenant(0)]
    public class T_ZLZP_WorkExperience
    {
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "ID")]
        public string Id { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "UserID")]
        public string UserID { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "Company")]
        public string Company { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "Position")]
        public string Position { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "Industry")]
        public string Industry { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "Salary")]
        public string Salary { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "WorkYear")]
        public string WorkYear { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "JobDescription")]
        public string JobDescription { get; set; }
    }
}
