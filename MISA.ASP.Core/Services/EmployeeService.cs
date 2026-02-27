using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.DTOs.Responses;
using MISA.ASP.Core.Entities;
using MISA.ASP.Core.Interfaces;

namespace MISA.ASP.Core.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;

        public EmployeeService(IEmployeeRepo employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public async Task<ServiceResult<int>> ChangeEmployeeStatusByIds(int status, string ids)
        {
            try
            {
                var affected = await _employeeRepo.ChangeStatusByIds(status, ids);

                return ServiceResult<int>.Success(affected);
            }
            catch (ArgumentException ex)
            {
                return ServiceResult<int>.Failure(ex.Message);
            }
            catch (Exception)
            {
                return ServiceResult<int>.Failure("Lỗi server");
            }
        }

        public async Task<ServiceResult<int>> DeleteEmployeeByIds(string ids)
        {
            try
            {
                var affected = await _employeeRepo.DeleteByIds(ids);

                return ServiceResult<int>.Success(affected);
            }
            catch (ArgumentException ex)
            {
                return ServiceResult<int>.Failure(ex.Message);
            }
            catch (Exception)
            {
                return ServiceResult<int>.Failure("Lỗi server");
            }
        }

        public async Task<PagedResponse<Employee>> GetEmployeeList(GetEmployeesQuery query)
        {
            try
            {
                var (data, total) = await _employeeRepo.GetAllAsync(query);


                return new PagedResponse<Employee>
                {
                    Data = data,
                    Meta = new MetaData
                    {
                        Page = query.Page,
                        PageSize = query.PageSize,
                        Total = total
                    },
                    Error = null,
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                return new PagedResponse<Employee>
                {
                    Data = null,
                    Meta = null,
                    Error = ex.Message,
                };
            }
        }
    }
}
