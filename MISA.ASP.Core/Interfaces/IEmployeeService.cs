using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.DTOs.Responses;
using MISA.ASP.Core.Entities;

namespace MISA.ASP.Core.Interfaces
{
    public interface IEmployeeService
    {
        Task<PagedResponse<Employee>> GetEmployeeList(GetEmployeesQuery query);
        Task<ServiceResult<int>> DeleteEmployeeByIds(string ids);
        Task<ServiceResult<int>> ChangeEmployeeStatusByIds(int status, string ids);
        Task<ServiceResult<Guid>> CreateEmployee(CreateEmployeeRequest request);
        Task<ServiceResult<EmployeeDetailResponse>> GetEmployeeDetail(Guid id);
        Task<ServiceResult<int>> UpdateEmployee(UpdateEmployeeRequest request);
    }
}
