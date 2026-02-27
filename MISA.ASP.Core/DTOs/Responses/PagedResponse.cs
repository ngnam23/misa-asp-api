using System;
using System.Collections.Generic;
using System.Text;

namespace MISA.ASP.Core.DTOs.Responses
{
    public class PagedResponse<T>
    {
        public IEnumerable<T>? Data { get; set; }
        public MetaData? Meta { get; set; }
        public string? Error { get; set; }
        public bool IsSuccess { get; set; } = false;
    }

    public class MetaData
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
    }
}
