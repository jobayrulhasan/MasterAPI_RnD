using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Contracts.Users
{
    public class UpdateUserRequest
    {
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
