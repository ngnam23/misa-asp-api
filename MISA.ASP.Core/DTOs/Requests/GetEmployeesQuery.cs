using System;
using System.Collections.Generic;
using System.Text;

namespace MISA.ASP.Core.DTOs.Requests
{
    public class GetEmployeesQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Từ khóa tìm kiếm (Mã / Tên / SĐT)
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// Giới tính (0 = Nữ, 1 = Nam)
        /// </summary>
        public bool? Gender { get; set; }

        /// <summary>
        /// Chức danh
        /// </summary>
        public string? ContactTitle { get; set; }

        /// <summary>
        /// Mã đơn vị
        /// </summary>
        public string? UnitCode { get; set; }

        /// <summary>
        /// Trạng thái hoạt động
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
