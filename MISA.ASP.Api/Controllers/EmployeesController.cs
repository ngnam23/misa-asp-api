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
        private readonly IEmployeeRepo _employeeRepo;

        public EmployeesController(IEmployeeService employeeService, IEmployeeRepo employeeRepo)
        {
            _employeeService = employeeService;
            _employeeRepo = employeeRepo;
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

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            var result = await _employeeService.CreateEmployee(request);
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

        [HttpPut("status")]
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeDetail(Guid id)
        {
            var result = await _employeeService.GetEmployeeDetail(id);
            if (!result.IsSuccess)
                return NotFound(new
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

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] UpdateEmployeeRequest request)
        {
            var result = await _employeeService.UpdateEmployee(request);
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
            }
            );
        }

        [HttpGet("new-code")]
        public async Task<IActionResult> GetNewEmployeeCode()
        {
            var newCode = await _employeeRepo.GetNewEmployeeCode();
            return Ok(new
            {
                Success = true,
                Data = newCode
            }
            );
        }
    }
}
