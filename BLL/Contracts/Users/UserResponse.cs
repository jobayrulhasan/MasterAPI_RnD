using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Contracts.Users
{
    public class UserResponse
    {
        //public int Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public bool IsActive { get; set; }
    }
}
