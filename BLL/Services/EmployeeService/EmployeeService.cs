using BLL.Contracts.Employee;
using BLL.Interfaces.EmployeeInterfaces;
using Infrastructure.Entities.EmployeeEntity;
using Infrastructure.Interfaces.EmployeeInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateAsync(EmployeeVM vm)
        {
            var employee = new Employee
            {
                Name = vm.Name,
                Email = vm.Email,
                Position = vm.Position,
                IsActive = true
            };

            await _repo.AddAsync(employee);
        }

        public async Task<EmployeeVM> UpdateAsync(int id, EmployeeVM vm)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null)
                throw new Exception("Employee not found");

            employee.Name = vm.Name;
            employee.Email = vm.Email;
            employee.Position = vm.Position;
            employee.IsActive = vm.IsActive;

            await _repo.UpdateAsync(employee);

            return new EmployeeVM
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Position = employee.Position,
                IsActive = employee.IsActive
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null)
                return false;

            await _repo.DeleteAsync(employee);
            return true;
        }

        public async Task<EmployeeVM?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            return new EmployeeVM
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Position = e.Position,
                IsActive = e.IsActive
            };
        }

        public async Task<IEnumerable<EmployeeVM>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();

            return list.Select(e => new EmployeeVM
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Position = e.Position,
                IsActive = e.IsActive
            });
        }
    }
}