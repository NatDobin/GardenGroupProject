using GardenGroupProject.Models;

namespace GardenGroupProject.Repositories;

public interface IEmployeesRepository
{
    // CREATE
    Task CreateAsync(Employee employee);
        
    // READ
    Task<List<Employee>> GetAllAsync();
    Task<Employee> GetByIdAsync(string id);
    Task<Employee> GetByEmployeeIdAsync(int employeeId);
    Task<List<Employee>> GetByRoleAsync(string role);
    Task<List<Employee>> GetByBranchAsync(string branch);
        
    // UPDATE
    Task UpdateAsync(string id, Employee employee);
    Task DeactivateAsync(string id);
        
    // DELETE
    Task DeleteAsync(string id);
}