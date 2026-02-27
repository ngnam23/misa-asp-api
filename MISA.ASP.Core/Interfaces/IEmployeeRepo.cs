using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.Entities;

namespace MISA.ASP.Core.Interfaces
{
    public interface IEmployeeRepo
    {
        Task<(List<Employee> Data, int Total)> GetAllAsync(GetEmployeesQuery query);
        Task<int> DeleteByIds(string ids);
        Task<int> ChangeStatusByIds(int status, string ids);
    }
}
