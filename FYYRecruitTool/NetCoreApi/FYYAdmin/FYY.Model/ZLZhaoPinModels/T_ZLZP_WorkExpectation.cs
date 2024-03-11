using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Model.ZLZhaoPinModels
{
    /// <summary>
    /// 智联招聘-求职期望
    /// </summary>
    [SugarTable("T_ZLZP_WorkExpectation", "智联招聘-求职期望")]
    [Tenant(0)]
    public class T_ZLZP_WorkExpectation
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
        /// 期望岗位 
        ///</summary>
        [SugarColumn(ColumnName = "DesiredPosition")]
        public string DesiredPosition { get; set; }
        /// <summary>
        /// 期望薪资 
        ///</summary>
        [SugarColumn(ColumnName = "SalaryExpectation")]
        public string SalaryExpectation { get; set; }
        /// <summary>
        /// 期望工作地点 
        ///</summary>
        [SugarColumn(ColumnName = "DesiredJobLocation")]
        public string DesiredJobLocation { get; set; }
        /// <summary>
        /// 期望行业 
        ///</summary>
        [SugarColumn(ColumnName = "DesiredIndustry")]
        public string DesiredIndustry { get; set; }
        /// <summary>
        /// 期望工作性质 
        ///</summary>
        [SugarColumn(ColumnName = "ExpectedNatureOfWork")]
        public string ExpectedNatureOfWork { get; set; }
    }
}
