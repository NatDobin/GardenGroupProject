using GardenGroupProject.Data;
using GardenGroupProject.Models;
using MongoDB.Driver;

namespace GardenGroupProject.Repositories;

public class DbEmployeesRepository : IEmployeesRepository
{
    private readonly IMongoCollection<Employee> _employees;
    private IEmployeesRepository _employeesRepositoryImplementation;

    public DbEmployeesRepository(MongoDbContext context)
        {
            _employees = context.Employees;
        }

        // CREATE - create new employee
        public async Task CreateAsync(Employee employee)
        {
            await _employees.InsertOneAsync(employee);
        }

        // READ - get all employees
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _employees.Find(_ => true).ToListAsync();
        }

        // READ - get employee by ObjectId
        public async Task<Employee> GetByIdAsync(string id)
        {
            return await _employees.Find(e => e.Id == id).FirstOrDefaultAsync();
        }

        // READ - get employee by employeeId
        public async Task<Employee> GetByEmployeeIdAsync(int employeeId)
        {
            return await _employees.Find(e => e.EmployeeId == employeeId).FirstOrDefaultAsync();
        }

        // READ - get employee by role 
        public async Task<List<Employee>> GetByRoleAsync(string role)
        {
            return await _employees.Find(e => e.Role == role).ToListAsync();
        }

        // READ - get employee by branch
        public async Task<List<Employee>> GetByBranchAsync(string branch)
        {
            return await _employees.Find(e => e.Branch == branch).ToListAsync();
        }

        // UPDATE - update employee
        public async Task UpdateAsync(string id, Employee employee)
        {
            await _employees.ReplaceOneAsync(e => e.Id == id, employee);
        }

        // UPDATE - deactivate employee user (without deleting)
        public async Task DeactivateAsync(string id)
        {
            var filter = Builders<Employee>.Filter.Eq(e => e.Id, id);
            var update = Builders<Employee>.Update.Set(e => e.IsActive, false);
            await _employees.UpdateOneAsync(filter, update);
        }

        // DELETE - delete employee
        public async Task DeleteAsync(string id)
        {
            await _employees.DeleteOneAsync(e => e.Id == id);
        }
}