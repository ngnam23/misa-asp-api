using System.ComponentModel.DataAnnotations;

namespace MISA.ASP.Core.DTOs.Requests
{
    public class UpdateEmployeeRequest
    {
        [Required(ErrorMessage = "ID nhân viên không để trống")]
        public Guid EmployeeID { get; set; }

        [Required(ErrorMessage = "Mã nhân viên không để trống")]
        public string EmployeeCode { get; set; } = null!;

        [Required(ErrorMessage = "Tên nhân viên không để trống")]
        public string EmployeeName { get; set; } = null!;

        public bool? IsCustomer { get; set; }

        public bool? IsSupplier { get; set; }

        [Required(ErrorMessage = "Đơn vị không để trống")]
        public Guid UnitID { get; set; }

        public string? AccountsReceivable { get; set; }

        public string? AccountsPayable { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public bool? Gender { get; set; }

        public string? PassportNumber { get; set; }

        public string? CCCDNumber { get; set; }

        public DateTime? DateOfIssuance { get; set; }

        public string? IssuingAuthority { get; set; }

        public string? ContactTitle { get; set; }

        public decimal? SalaryNegotiable { get; set; }

        public decimal? SalaryCoefficient { get; set; }

        public decimal? SalarySubjectInsuranceContributions { get; set; }

        public string? TaxCode { get; set; }

        public byte? LoaiHopDong { get; set; }

        public byte? NumberOfDependents { get; set; }

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public string? LandlinePhone { get; set; }

        public string? Email { get; set; }

        public string? BankNumber { get; set; }

        public string? BankName { get; set; }

        public string? BankAddress { get; set; }

        public string? BankCity { get; set; }
    }
}
