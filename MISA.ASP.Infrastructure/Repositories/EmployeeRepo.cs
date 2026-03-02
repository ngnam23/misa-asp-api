using Dapper;
using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.DTOs.Responses;
using MISA.ASP.Core.Entities;
using MISA.ASP.Core.Interfaces;
using MISA.ASP.Infrastructure.Persistence;
using System.Data;

namespace MISA.ASP.Infrastructure.Repositories
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly DapperContext _dapperContext;

        public EmployeeRepo(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<int> ChangeStatusByIds(int status, string ids)
        {
            if (status != 0 && status != 1)
            {
                throw new ArgumentException("Trạng thái không hợp lệ");
            }
            if (string.IsNullOrWhiteSpace(ids))
                throw new ArgumentException("Danh sách id trống");

            var idList = ids
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id =>
                {
                    if (!Guid.TryParse(id.Trim(), out var parsedId))
                        throw new ArgumentException($"Guid không hợp lệ: {id}");
                    return parsedId;
                })
                .Distinct()
                .ToList();

            if (!idList.Any())
                throw new ArgumentException("Danh sách id không hợp lệ");

            var sql = @"
                    UPDATE Employee
                    SET IsActive = @Status,
                    ModifiedDate = GETDATE()
                    WHERE EmployeeID IN @Ids
                    AND IsDeleted = 0
                ";

            using var connection = _dapperContext.CreateConnection();

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                Status = status,
                Ids = idList
            });

            return affectedRows;
        }

        public async Task<bool> CheckEmployeeCodeExist(string employeeCode)
        {
            var sql = "SELECT COUNT(1) FROM Employee WHERE EmployeeCode = @EmployeeCode";
            using var connection = _dapperContext.CreateConnection();

            var result = await connection.ExecuteScalarAsync<int>(sql, new
            {
                EmployeeCode = employeeCode
            });

            return result > 0;
        }

        public async Task<Guid> Create(CreateEmployeeRequest request)
        {
            // 1. Check trùng EmployeeCode
            var isExist = await CheckEmployeeCodeExist(request.EmployeeCode);
            if (isExist)
            {
                throw new ArgumentException("Mã nhân viên đã tồn tại");
            }
            var id = Guid.NewGuid();

            var sql = @"INSERT INTO Employee
                    (
                        EmployeeID,
                        EmployeeCode,
                        EmployeeName,
                        IsCustomer,
                        IsSupplier,
                        UnitID,
                        AccountsReceivable,
                        AccountsPayable,
                        DateOfBirth,
                        Gender,
                        PassportNumber,
                        CCCDNumber,
                        DateOfIssuance,
                        IssuingAuthority,
                        ContactTitle,
                        SalaryNegotiable,
                        SalaryCoefficient,
                        SalarySubjectInsuranceContributions,
                        TaxCode,
                        LoaiHopDong,
                        NumberOfDependents,
                        Address,
                        PhoneNumber,
                        LandlinePhone,
                        Email,
                        BankNumber,
                        BankName,
                        BankAddress,
                        BankCity,
                        CreatedDate
                    )
                    VALUES
                    (
                        @EmployeeID,
                        @EmployeeCode,
                        @EmployeeName,
                        @IsCustomer,
                        @IsSupplier,
                        @UnitID,
                        @AccountsReceivable,
                        @AccountsPayable,
                        @DateOfBirth,
                        @Gender,
                        @PassportNumber,
                        @CCCDNumber,
                        @DateOfIssuance,
                        @IssuingAuthority,
                        @ContactTitle,
                        @SalaryNegotiable,
                        @SalaryCoefficient,
                        @SalarySubjectInsuranceContributions,
                        @TaxCode,
                        @LoaiHopDong,
                        @NumberOfDependents,
                        @Address,
                        @PhoneNumber,
                        @LandlinePhone,
                        @Email,
                        @BankNumber,
                        @BankName,
                        @BankAddress,
                        @BankCity,
                        GETDATE()
                    )";

            using var connection = _dapperContext.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(sql, new
                {
                    EmployeeID = id,
                    request.EmployeeCode,
                    request.EmployeeName,
                    request.IsCustomer,
                    request.IsSupplier,
                    request.UnitID,
                    request.AccountsReceivable,
                    request.AccountsPayable,
                    request.DateOfBirth,
                    request.Gender,
                    request.PassportNumber,
                    request.CCCDNumber,
                    request.DateOfIssuance,
                    request.IssuingAuthority,
                    request.ContactTitle,
                    request.SalaryNegotiable,
                    request.SalaryCoefficient,
                    request.SalarySubjectInsuranceContributions,
                    request.TaxCode,
                    request.LoaiHopDong,
                    request.NumberOfDependents,
                    request.Address,
                    request.PhoneNumber,
                    request.LandlinePhone,
                    request.Email,
                    request.BankNumber,
                    request.BankName,
                    request.BankAddress,
                    request.BankCity
                }, transaction);
                await IncreaseNewEmployeeCodeAsync(connection, transaction);

                transaction.Commit();
                return id;

            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<int> DeleteByIds(string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
                throw new ArgumentException("Danh sách id trống");

            var idList = ids
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id =>
                {
                    if (!Guid.TryParse(id.Trim(), out var parsedId))
                        throw new ArgumentException($"Guid không hợp lệ: {id}");
                    return parsedId;
                })
                .Distinct()
                .ToList();

            if (!idList.Any())
                throw new ArgumentException("Danh sách id không hợp lệ");


            var sql = @"
                    UPDATE Employee
                    SET IsDeleted = 1,
                    DeletedDate = GETDATE()
                    WHERE EmployeeID IN @Ids
                    AND IsDeleted = 0
                ";

            using var connection = _dapperContext.CreateConnection();

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                Ids = idList
            });

            return affectedRows;
        }

        public async Task<(List<Employee> Data, int Total)> GetAllAsync(GetEmployeesQuery query)
        {
            var hasKeyword = !string.IsNullOrWhiteSpace(query.Keyword);
            var hasContactTitle = !string.IsNullOrWhiteSpace(query.ContactTitle);

            var sql = @"
                    SELECT 
                    e.*,
                    u.UnitCode, u.UnitName
                    FROM Employee e
                    LEFT JOIN Unit u ON e.UnitID = u.UnitID
                    WHERE e.IsDeleted = 0
                ";

            if (hasKeyword)
            {
                sql += @"
                    AND (
                    CONTAINS(e.EmployeeName,   @FullTextKeyword)
                    OR e.EmployeeCode LIKE '%' + @Keyword + '%'
                    OR e.PhoneNumber LIKE '%' + @Keyword + '%'
                    )
                ";
            }

            sql += @"
                AND (@Gender       IS NULL OR e.Gender       = @Gender)
                AND (@UnitCode     IS NULL OR u.UnitCode     = @UnitCode)
                AND (@IsActive     IS NULL OR e.IsActive     = @IsActive)";

            if (hasContactTitle)
            {
                sql += @"
                    AND CONTAINS(e.ContactTitle, @ContactTitleFullText)
                ";
            }


            sql += @"
                ORDER BY e.CreatedDate DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;

                -- Count
                SELECT COUNT(1)
                FROM Employee e
                LEFT JOIN Unit u ON e.UnitID = u.UnitID
                WHERE e.IsDeleted = 0
            ";

            if (hasKeyword)
            {
                sql += @"
                    AND (
                    CONTAINS(e.EmployeeName,   @FullTextKeyword)
                    OR e.EmployeeCode LIKE '%' + @Keyword + '%'
                    OR e.PhoneNumber LIKE '%' + @Keyword + '%'
                    )
                ";
            }

            sql += @"
                AND (@Gender       IS NULL OR e.Gender       = @Gender)
                AND (@UnitCode     IS NULL OR u.UnitCode     = @UnitCode)
                AND (@IsActive     IS NULL OR e.IsActive     = @IsActive)";
            if (hasContactTitle)
            {
                sql += @"
                AND CONTAINS(e.ContactTitle, @ContactTitleFullText)
                ";
            }


            var param = new
            {
                query.Keyword,
                FullTextKeyword = hasKeyword ? $"\"{query.Keyword}*\"" : null,
                Gender = query.Gender,
                UnitCode = query.UnitCode,
                IsActive = query.IsActive,
                ContactTitleFullText = hasContactTitle ? $"\"{query.ContactTitle}*\"" : null,
                Offset = (query.Page - 1) * query.PageSize,
                PageSize = query.PageSize
            };

            using var connection = _dapperContext.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, param);

            var data = await multi.ReadAsync<Employee>();
            var total = await multi.ReadFirstAsync<int>();

            return (data.ToList(), total);
        }

        public async Task<EmployeeDetailResponse> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Không tìm thấy nhân viên có id như trên");
            }
            var sql = @"SELECT 
                        EmployeeID,
                        EmployeeCode,
                        EmployeeName,
                        IsCustomer,
                        IsSupplier,
                        UnitID,
                        AccountsReceivable,
                        AccountsPayable,
                        DateOfBirth,
                        Gender,
                        PassportNumber,
                        CCCDNumber,
                        DateOfIssuance,
                        IssuingAuthority,
                        ContactTitle,
                        SalaryNegotiable,
                        SalaryCoefficient,
                        SalarySubjectInsuranceContributions,
                        TaxCode,
                        LoaiHopDong,
                        NumberOfDependents,
                        Address,
                        PhoneNumber,
                        LandlinePhone,
                        Email,
                        BankNumber,
                        BankName,
                        BankAddress,
                        BankCity,
                        IsActive,
                        CreatedDate,
                        CreatedBy,
                        ModifiedDate,
                        ModifiedBy
                    FROM Employee
                    WHERE EmployeeID = @EmployeeID";

            using var connection = _dapperContext.CreateConnection();
            var employee = await connection.QueryFirstOrDefaultAsync<EmployeeDetailResponse>(
                sql,
                new { EmployeeID = id }
            );
            if (employee == null)
                throw new ArgumentException("Khách hàng không tồn tại");

            return employee;
        }

        public async Task<bool> ExistsIDAsync(Guid employeeId)
        {
            using var connection = _dapperContext.CreateConnection();
            var sql = @"SELECT COUNT(1)
                    FROM Employee
                    WHERE EmployeeID = @EmployeeID
                    AND IsDeleted = 0";

            var count = await connection.ExecuteScalarAsync<int>(sql, new
            {
                EmployeeID = employeeId
            });

            return count > 0;
        }

        public async Task<bool> CheckEmployeeCodeExistsForUpdate(string employeeCode, Guid employeeId)
        {
            using var connection = _dapperContext.CreateConnection();
            var sql = @"SELECT COUNT(1) 
                    FROM Employee 
                    WHERE EmployeeCode = @EmployeeCode
                    AND EmployeeID <> @EmployeeID";

            var result = await connection.ExecuteScalarAsync<int>(sql, new
            {
                EmployeeCode = employeeCode,
                EmployeeID = employeeId
            });

            return result > 0;
        }
        public async Task<int> Update(UpdateEmployeeRequest request)
        {
            // 1. Check nhân viên tồn tại
            var existEmployee = await ExistsIDAsync(request.EmployeeID);
            if (!existEmployee)
                throw new ArgumentException("Nhân viên không tồn tại");

            // 2. Check trùng EmployeeCode
            var isExistCode = await CheckEmployeeCodeExistsForUpdate(request.EmployeeCode, request.EmployeeID);
            if (isExistCode)
            {
                throw new ArgumentException("Mã nhân viên đã tồn tại");
            }

            var sql = @"UPDATE Employee SET
                        EmployeeCode = @EmployeeCode,
                        EmployeeName = @EmployeeName,
                        IsCustomer = @IsCustomer,
                        IsSupplier = @IsSupplier,
                        UnitID = @UnitID,
                        AccountsReceivable = @AccountsReceivable,
                        AccountsPayable = @AccountsPayable,
                        DateOfBirth = @DateOfBirth,
                        Gender = @Gender,
                        PassportNumber = @PassportNumber,
                        CCCDNumber = @CCCDNumber,
                        DateOfIssuance = @DateOfIssuance,
                        IssuingAuthority = @IssuingAuthority,
                        ContactTitle = @ContactTitle,
                        SalaryNegotiable = @SalaryNegotiable,
                        SalaryCoefficient = @SalaryCoefficient,
                        SalarySubjectInsuranceContributions = @SalarySubjectInsuranceContributions,
                        TaxCode = @TaxCode,
                        LoaiHopDong = @LoaiHopDong,
                        NumberOfDependents = @NumberOfDependents,
                        Address = @Address,
                        PhoneNumber = @PhoneNumber,
                        LandlinePhone = @LandlinePhone,
                        Email = @Email,
                        BankNumber = @BankNumber,
                        BankName = @BankName,
                        BankAddress = @BankAddress,
                        BankCity = @BankCity,
                        ModifiedDate = GETDATE()
                    WHERE EmployeeID = @EmployeeID";

            using var connection = _dapperContext.CreateConnection();
            var rows = await connection.ExecuteAsync(sql, request);

            if (rows == 0)
                throw new ArgumentException("Cập nhật thất bại");
            return rows;
        }

        public async Task<int> IncreaseNewEmployeeCodeAsync(IDbConnection connection, IDbTransaction transaction)
        {
            var sql = @"
                    UPDATE CodeGenerator
                    SET CurrentNumber = CurrentNumber + 1
                    OUTPUT INSERTED.CurrentNumber
                    WHERE CodeType = 'EMPLOYEE';
                ";

            var newNumber = await connection
                .ExecuteScalarAsync<int>(sql, transaction: transaction);

            return newNumber;

        }

        public async Task<string> GetNewEmployeeCode()
        {
            using var connection = _dapperContext.CreateConnection();
            var sql = @"SELECT CurrentNumber 
                          FROM CodeGenerator 
                          WHERE CodeType = 'EMPLOYEE'";
            var currentNumber = await connection
            .ExecuteScalarAsync<int>(sql);

            return $"NV{currentNumber.ToString("D5")}";
        }

    }
}
