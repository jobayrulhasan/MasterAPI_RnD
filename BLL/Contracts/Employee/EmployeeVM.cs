using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Contracts.Employee
{
    public class EmployeeVM
    {
        public int Id { get; set; }          
        public string? Name { get; set; }    
        public string? Email { get; set; }    
        public string? Position { get; set; }
        public bool IsActive { get; set; }
    }
}