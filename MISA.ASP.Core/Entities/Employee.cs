namespace MISA.ASP.Core.Entities
{
    public class Employee
    {
        /// <summary>
        /// Khóa chính - Tự sinh bằng NEWSEQUENTIALID() trong SQL Server
        /// </summary>
        public Guid EmployeeID { get; set; }

        /// <summary>
        /// Mã nhân viên - Không được trùng (UNIQUE)
        /// </summary>
        public string EmployeeCode { get; set; } = null!;

        /// <summary>
        /// Tên nhân viên
        /// </summary>
        public string EmployeeName { get; set; } = null!;

        /// <summary>
        /// Có phải khách hàng không (0/1)
        /// </summary>
        public bool? IsCustomer { get; set; }

        /// <summary>
        /// Có phải nhà cung cấp không (0/1)
        /// BIT - mặc định 0
        /// </summary>
        public bool? IsSupplier { get; set; }

        /// <summary>
        /// Mã đơn vị
        /// NVARCHAR(50)
        /// </summary>
        public string UnitCode { get; set; } = null!;
        public string? UnitName { get; set; } = null!;
        public Guid UnitID { get; set; }

        /// <summary>
        /// Tài khoản phải thu
        /// NVARCHAR(50)
        /// </summary>
        public string? AccountsReceivable { get; set; }

        /// <summary>
        /// Tài khoản phải trả
        /// NVARCHAR(50)
        /// </summary>
        public string? AccountsPayable { get; set; }

        /// <summary>
        /// Ngày sinh
        /// DATETIME2(7)
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Giới tính (0 = Nữ, 1 = Nam - tùy quy ước)
        /// BIT
        /// </summary>
        public bool? Gender { get; set; }

        /// <summary>
        /// Số hộ chiếu
        /// NVARCHAR(25)
        /// </summary>
        public string? PassportNumber { get; set; }

        /// <summary>
        /// Số CCCD/CMND
        /// NVARCHAR(25)
        /// </summary>
        public string? CCCDNumber { get; set; }

        /// <summary>
        /// Ngày cấp CCCD/Passport
        /// DATETIME2(7)
        /// </summary>
        public DateTime? DateOfIssuance { get; set; }

        /// <summary>
        /// Nơi cấp
        /// NVARCHAR(255)
        /// </summary>
        public string? IssuingAuthority { get; set; }

        /// <summary>
        /// Chức danh liên hệ
        /// NVARCHAR(100)
        /// </summary>
        public string? ContactTitle { get; set; }

        /// <summary>
        /// Lương thỏa thuận
        /// DECIMAL(18,4) - mặc định 0
        /// </summary>
        public decimal? SalaryNegotiable { get; set; }

        /// <summary>
        /// Hệ số lương
        /// DECIMAL(18,4) - mặc định 0
        /// </summary>
        public decimal? SalaryCoefficient { get; set; }

        /// <summary>
        /// Lương đóng bảo hiểm
        /// DECIMAL(18,4) - mặc định 0
        /// </summary>
        public decimal? SalarySubjectInsuranceContributions { get; set; }

        /// <summary>
        /// Mã số thuế cá nhân
        /// NVARCHAR(20)
        /// </summary>
        public string? TaxCode { get; set; }

        /// <summary>
        /// Loại hợp đồng
        /// TINYINT - mặc định 0
        /// </summary>
        public byte? LoaiHopDong { get; set; }

        /// <summary>
        /// Số người phụ thuộc
        /// TINYINT - mặc định 0
        /// </summary>
        public byte? NumberOfDependents { get; set; }

        /// <summary>
        /// Địa chỉ
        /// NVARCHAR(255)
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Số điện thoại di động
        /// NVARCHAR(50)
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Số điện thoại bàn
        /// NVARCHAR(50)
        /// </summary>
        public string? LandlinePhone { get; set; }

        /// <summary>
        /// Email
        /// NVARCHAR(100)
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Số tài khoản ngân hàng
        /// NVARCHAR(50)
        /// </summary>
        public string? BankNumber { get; set; }

        /// <summary>
        /// Tên ngân hàng
        /// NVARCHAR(50)
        /// </summary>
        public string? BankName { get; set; }

        /// <summary>
        /// Địa chỉ ngân hàng
        /// NVARCHAR(255)
        /// </summary>
        public string? BankAddress { get; set; }

        /// <summary>
        /// Thành phố ngân hàng
        /// NVARCHAR(255)
        /// </summary>
        public string? BankCity { get; set; }

        /// <summary>
        /// Trạng thái hoạt động
        /// BIT NOT NULL - mặc định 1
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Cờ xóa mềm
        /// BIT NOT NULL - mặc định 0
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Ngày tạo (UTC)
        /// DATETIME2(7) - mặc định SYSUTCDATETIME()
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Người tạo - mặc định 'Admin'
        /// </summary>
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Ngày sửa
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Người sửa
        /// </summary>
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Ngày xóa mềm
        /// </summary>
        public DateTime? DeletedDate { get; set; }
    }
}
