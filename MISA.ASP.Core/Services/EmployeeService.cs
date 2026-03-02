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

        public async Task<ServiceResult<Guid>> CreateEmployee(CreateEmployeeRequest request)
        {
            try
            {
                var id = await _employeeRepo.Create(request);

                return ServiceResult<Guid>.Success(id);
            }
            catch (ArgumentException ex)
            {
                return ServiceResult<Guid>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                return ServiceResult<Guid>.Failure(ex.Message);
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
            catch (Exception ex)
            {
                return ServiceResult<int>.Failure(ex.Message);
            }
        }

        public async Task<ServiceResult<EmployeeDetailResponse>> GetEmployeeDetail(Guid id)
        {
            try
            {
                var employee = await _employeeRepo.GetById(id);

                return ServiceResult<EmployeeDetailResponse>.Success(employee);
            }
            catch (ArgumentException ex)
            {
                return ServiceResult<EmployeeDetailResponse>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                return ServiceResult<EmployeeDetailResponse>.Failure(ex.Message);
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

        public async Task<ServiceResult<int>> UpdateEmployee(UpdateEmployeeRequest request)
        {
            try
            {
                var rows = await _employeeRepo.Update(request);

                return ServiceResult<int>.Success(rows);
            }
            catch (ArgumentException ex)
            {
                return ServiceResult<int>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                return ServiceResult<int>.Failure(ex.Message);
            }
        }
    }
}
