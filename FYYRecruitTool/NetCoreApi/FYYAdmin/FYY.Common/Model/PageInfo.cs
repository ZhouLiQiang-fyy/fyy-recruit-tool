using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYY.Common.Model
{
    /// <summary>
    /// 分页信息
    /// </summary>
    public class PageInfo
    {
        /// <summary>
        /// 每页数据量
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 总数据量
        /// </summary>
        public int DataCount { get; set; } = 0;

        /// <summary>
        /// 最大页数
        /// </summary>
        public int PageCount
        {
            get
            {
                if (PageSize > 0)
                {
                    return DataCount % PageSize == 0 ? DataCount / PageSize : DataCount / PageSize + 1;
                }
                else
                {
                    return 0;
                }
            }
            set { }
        }

        /// <summary>
        /// 当前数据在第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
    }
}
