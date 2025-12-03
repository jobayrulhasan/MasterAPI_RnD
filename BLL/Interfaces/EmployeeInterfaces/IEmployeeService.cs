using BLL.Contracts.Employee;
using Infrastructure.Entities.EmployeeEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces.EmployeeInterfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(EmployeeVM vm);
        Task<EmployeeVM> UpdateAsync(int id, EmployeeVM vm);
        Task<bool> DeleteAsync(int id);
        Task<EmployeeVM?> GetByIdAsync(int id);
        Task<IEnumerable<EmployeeVM>> GetAllAsync();
    }
}
