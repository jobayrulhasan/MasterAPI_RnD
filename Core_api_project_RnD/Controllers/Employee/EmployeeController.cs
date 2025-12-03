using BLL.Contracts.Employee;
using BLL.Interfaces;
using BLL.Interfaces.EmployeeInterfaces;
using BLL.Services.EmployeeService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core_api_project_RnD.Controllers.Employee
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service ;
        }

        // CREATE
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("create")]
        public async Task<IActionResult> Create(EmployeeVM vm)
        {
            if (vm == null)
                return BadRequest("Employee data is required");

            await _service.CreateAsync(vm);

            return Ok(new { message = "Employee created successfully" });
        }

        // UPDATE
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, EmployeeVM vm)
        {
            var result = await _service.UpdateAsync(id, vm);
            return Ok(result);
        }

        // DELETE
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound();

            return Ok(new { message = "Employee removed successfully" });
        }

        // GET ALL
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // GET ONE
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            return employee == null ? NotFound() : Ok(employee);
        }
    }
}
