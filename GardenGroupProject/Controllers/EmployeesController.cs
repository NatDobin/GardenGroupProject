using GardenGroupProject.Models;
using GardenGroupProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GardenGroupProject.Controllers;

public class EmployeesController : Controller
{
        private readonly IEmployeesRepository _employeesRepository;

        public EmployeesController(IEmployeesRepository employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }

        // GET: /Employee/Index - display all employees
        public async Task<IActionResult> Index()
        {
            try
            {
                var employees = await _employeesRepository.GetAllAsync();
                return View(employees);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error loading employees: {ex.Message}";
                return View(new List<Employee>());
            }
        }

        // GET: /Employee/Details/id - display employees' details
        public async Task<IActionResult> Details(string id)
        {
            try
            {
                var employee = await _employeesRepository.GetByIdAsync(id);
                
                if (employee == null)
                {
                    return NotFound();
                }
                
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Employee/Create 
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Employee/Create - create new employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    employee.CreatedAt = DateTime.UtcNow;
                    employee.UpdatedAt = DateTime.UtcNow;
                    employee.IsActive = true;
                    
                    await _employeesRepository.CreateAsync(employee);
                    
                    TempData["SuccessMessage"] = "Employee created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error creating employee: {ex.Message}";
                return View(employee);
            }
        }

        // GET: /Employee/Edit/id
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var employee = await _employeesRepository.GetByIdAsync(id);
                
                if (employee == null)
                {
                    return NotFound();
                }
                
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Employee/Edit/id - update employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Employee employee)
        {
            try
            {
                if (id != employee.Id)
                {
                    return BadRequest();
                }

                if (ModelState.IsValid)
                {
                    employee.UpdatedAt = DateTime.UtcNow;
                    await _employeesRepository.UpdateAsync(id, employee);
                    
                    TempData["SuccessMessage"] = "Employee updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error updating employee: {ex.Message}";
                return View(employee);
            }
        }

        // GET: /Employee/Delete/id 
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var employee = await _employeesRepository.GetByIdAsync(id);
                
                if (employee == null)
                {
                    return NotFound();
                }
                
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Employee/Delete/id - delete employee
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _employeesRepository.DeleteAsync(id);
                
                TempData["SuccessMessage"] = "Employee deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error deleting employee: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Employee/ByRole?role=service_desk - role filter
        public async Task<IActionResult> ByRole(string role)
        {
            try
            {
                var employees = await _employeesRepository.GetByRoleAsync(role);
                ViewData["FilterRole"] = role;
                return View("Index", employees);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("Index", new List<Employee>());
            }
        }

        // GET: /Employee/ByBranch?branch=Amsterdam - branch filter
        public async Task<IActionResult> ByBranch(string branch)
        {
            try
            {
                var employees = await _employeesRepository.GetByBranchAsync(branch);
                ViewData["FilterBranch"] = branch;
                return View("Index", employees);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("Index", new List<Employee>());
            }
        }
    }
