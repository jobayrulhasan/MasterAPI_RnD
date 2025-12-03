using BLL.Contracts;
using BLL.Contracts.Users;
using BLL.Interfaces;
using Infrastructure.Entities;
using Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
        {
            if (await _repo.ExistsByUsernameAsync(request.Username))
            {
                return new UserResponse
                {
                    Success = false,
                    Message = "Username already exists"
                };
            }

            var user = new User
            {
                Username = request.Username,
                Role = request.Role,
                Password = HashPassword(request.Password),
                IsActive = true
            };

            await _repo.AddAsync(user);

            return new UserResponse
            {
                Username = user.Username,
                Role = user.Role,
                IsActive = user.IsActive
            };
        }

        public async Task<UserResponse> UpdateUserAsync(int id, UpdateUserRequest request)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
            {
                return new UserResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            user.Role = request.Role;
            user.IsActive = request.IsActive;

            await _repo.UpdateAsync(user);

            return new UserResponse
            {
                Success = true,
                Message = "User updated successfully",
                Username = user.Username,
                Role = user.Role,
                IsActive = user.IsActive
            };
        }

        public async Task<UserResponse> DeleteUserAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);

            if (user == null)
            {
                return new UserResponse
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            await _repo.DeleteAsync(user);

            return new UserResponse
            {
                Success = true,
                Message = "User deleted successfully"
            };
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }


        // NEW: Get users by role
        public async Task<IEnumerable<UserResponse>> GetUsersByRoleAsync(string role)
        {
            var users = await _repo.GetByRoleAsync(role);
            return users.Select(u => new UserResponse
            {
                Username = u.Username,
                Role = u.Role,
                IsActive = u.IsActive
            });
        }
    }
}
