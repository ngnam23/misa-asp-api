using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.DTOs.Responses;
using MISA.ASP.Core.Entities;

namespace MISA.ASP.Core.Interfaces
{
    public interface IEmployeeRepo
    {
        Task<(List<Employee> Data, int Total)> GetAllAsync(GetEmployeesQuery query);
        Task<int> DeleteByIds(string ids);
        Task<int> ChangeStatusByIds(int status, string ids);
        Task<Guid> Create(CreateEmployeeRequest request);
        Task<bool> CheckEmployeeCodeExist(string employeeCode);
        Task<EmployeeDetailResponse> GetById(Guid id);

        Task<int> Update(UpdateEmployeeRequest request);
        Task<string> GetNewEmployeeCode();

    }
}
