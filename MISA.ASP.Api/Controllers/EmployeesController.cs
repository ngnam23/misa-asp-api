using Microsoft.AspNetCore.Mvc;
using MISA.ASP.Core.DTOs.Requests;
using MISA.ASP.Core.Interfaces;

namespace MISA.ASP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers([FromQuery] GetEmployeesQuery query)
        {
            var result = await _employeeService.GetEmployeeList(query);
            if (result.IsSuccess)
            {
                return Ok(new
                {
                    Success = true,
                    Data = result
                });
            }
            return NotFound(new
            {
                Success = false,
                Message = result.Error
            });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEmployeeByIds([FromBody] string ids)
        {
            var result = await _employeeService.DeleteEmployeeByIds(ids);
            if (!result.IsSuccess)
                return BadRequest(new
                {
                    Success = false,
                    Message = result.Error
                });

            return Ok(new
            {
                Success = true,
                Data = result.Data
            });
        }

        [HttpPut("ChangeStatus")]
        public async Task<IActionResult> ChangeEmployeeStatusByIds([FromBody] UpdateStatusRequest request)
        {
            var result = await _employeeService.ChangeEmployeeStatusByIds(request.Status, request.Ids);
            if (!result.IsSuccess)
                return BadRequest(new
                {
                    Success = false,
                    Message = result.Error
                });

            return Ok(new
            {
                Success = true,
                Data = result.Data
            });
        }
    }
}
