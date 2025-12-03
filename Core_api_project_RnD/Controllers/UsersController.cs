using BLL.Contracts;
using BLL.Contracts.Users;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core_api_project_RnD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        // Create first SuperAdmin
        [HttpPost("create-first-superadmin")]
        [AllowAnonymous]  // No JWT required
        public async Task<IActionResult> CreateFirstSuperAdmin(CreateUserRequest request)
        {
            var existingSuperAdmins = await _service.GetUsersByRoleAsync("SuperAdmin");
            if (existingSuperAdmins.Any())
                return BadRequest("Super admin already exists");

            request.Role = "SuperAdmin"; // Force role
            var result = await _service.CreateUserAsync(request);
            return Ok(result);
        }

        //protected endpoint
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser(CreateUserRequest request)
        {
            var result = await _service.CreateUserAsync(request);
            return Ok(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
        {
            var result = await _service.UpdateUserAsync(id, request);
            return Ok(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _service.DeleteUserAsync(id);
            return Ok("User deleted successfully");
        }
    }
}