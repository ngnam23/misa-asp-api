
using System.ComponentModel.DataAnnotations;

namespace MISA.ASP.Core.DTOs.Requests
{
    public class UpdateStatusRequest
    {
        [Required]
        [Range(0, 1, ErrorMessage = "Status chỉ được phép 0 hoặc 1")]
        public int Status { get; set; }

        public string? Ids { get; set; } = string.Empty;
    }
}
