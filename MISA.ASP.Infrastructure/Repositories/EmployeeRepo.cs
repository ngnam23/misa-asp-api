using Dapper;
using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.Entities;
using MISA.ASP.Core.Interfaces;
using MISA.ASP.Infrastructure.Persistence;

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

            var sql = @"
                    SELECT *
                    FROM Employee
                    WHERE IsDeleted = 0
                ";

            if (hasKeyword)
            {
                sql += @"
                    AND (
                    CONTAINS(EmployeeName, @FullTextKeyword)
                    OR CONTAINS(ContactTitle, @FullTextKeyword)
                    OR PhoneNumber LIKE '%' + @Keyword + '%'
                    )
                ";
            }

            sql += @"
                AND (@Gender IS NULL OR Gender = @Gender)

                AND (@UnitCode IS NULL OR UnitCode = @UnitCode)
                AND (@IsActive IS NULL OR IsActive = @IsActive)
                ORDER BY CreatedDate DESC
                OFFSET (@Offset) ROWS
                FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(1)
                FROM Employee
                WHERE IsDeleted = 0
            ";

            if (hasKeyword)
            {
                sql += @"
                    AND (
                    CONTAINS(EmployeeName, @FullTextKeyword)
                    OR CONTAINS(ContactTitle, @FullTextKeyword)
                    OR PhoneNumber LIKE '%' + @Keyword + '%'
                    )
                ";
            }

            sql += @"
                AND (@Gender IS NULL OR Gender = @Gender)
                AND (@UnitCode IS NULL OR UnitCode = @UnitCode)
                AND (@IsActive IS NULL OR IsActive = @IsActive);
            ";

            var param = new
            {
                query.Keyword,
                FullTextKeyword = hasKeyword
                    ? $"\"{query.Keyword}*\""
                    : null,
                query.Gender,
                query.UnitCode,
                query.IsActive,
                Offset = (query.Page - 1) * query.PageSize,
                query.PageSize
            };

            using var connection = _dapperContext.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, param);

            var data = await multi.ReadAsync<Employee>();
            var total = await multi.ReadFirstAsync<int>();

            return (data.ToList(), total);
        }
    }
}
