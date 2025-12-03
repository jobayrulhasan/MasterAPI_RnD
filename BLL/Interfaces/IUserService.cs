using BLL.Contracts;
using BLL.Contracts.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse> CreateUserAsync(CreateUserRequest request);
        Task<UserResponse> UpdateUserAsync(int id, UpdateUserRequest request);
        Task<UserResponse> DeleteUserAsync(int id);

        //Get users by role
        Task<IEnumerable<UserResponse>> GetUsersByRoleAsync(string role);
    }
}
