using GardenGroupProject.Models;
using GardenGroupProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GardenGroupProject.Controllers;

    public class TicketsController : Controller
    {
        private readonly ITicketsRepository _ticketsRepository;
        private readonly IEmployeesRepository _employeesRepository;
        private readonly TicketFilter _ticketFilter;

        public TicketsController(ITicketsRepository ticketsRepository, IEmployeesRepository employeesRepository)
        {
            _ticketsRepository = ticketsRepository;
            _employeesRepository = employeesRepository;
            _ticketFilter = new TicketFilter();
        }

        // GET: /Ticket/Index - display all tickets
        public async Task<IActionResult> Index()
        {
            try
            {
                var tickets = await _ticketsRepository.GetAllAsync();
                return View(tickets);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error loading tickets: {ex.Message}";
                return View(new List<Ticket>());
            }
        }

        // GET: /Ticket/Details/id - display ticket's details
        public async Task<IActionResult> Details(string id)
        {
            try
            {
                var ticket = await _ticketsRepository.GetByIdAsync(id);
                
                if (ticket == null)
                {
                    return NotFound();
                }
                
                return View(ticket);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Ticket/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Ticket/Create - create new ticket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ticket.CreatedAt = DateTime.UtcNow;
                    ticket.UpdatedAt = DateTime.UtcNow;
                    ticket.Status = "Open"; // новые тикеты всегда Open
                    
                    await _ticketsRepository.CreateAsync(ticket);
                    
                    TempData["SuccessMessage"] = "Ticket created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(ticket);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error creating ticket: {ex.Message}";
                return View(ticket);
            }
        }

        // GET: /Ticket/Edit/id 
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var ticket = await _ticketsRepository.GetByIdAsync(id);
                
                if (ticket == null)
                {
                    return NotFound();
                }
                
                return View(ticket);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Ticket/Edit/id - update ticket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Ticket ticket)
        {
            try
            {
                if (id != ticket.Id)
                {
                    return BadRequest();
                }

                if (ModelState.IsValid)
                {
                    await _ticketsRepository.UpdateAsync(id, ticket);
                    
                    TempData["SuccessMessage"] = "Ticket updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(ticket);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error updating ticket: {ex.Message}";
                return View(ticket);
            }
        }

        // GET: /Ticket/Delete/id
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var ticket = await _ticketsRepository.GetByIdAsync(id);
                
                if (ticket == null)
                {
                    return NotFound();
                }
                
                return View(ticket);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Ticket/Delete/id - delete ticket
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _ticketsRepository.DeleteAsync(id);
                
                TempData["SuccessMessage"] = "Ticket deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error deleting ticket: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Ticket/UpdateStatus - update ticket status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(string id, string newStatus, int changedByEmployeeId)
        {
            try
            {
                await _ticketsRepository.UpdateStatusAsync(id, newStatus, changedByEmployeeId);
                
                TempData["SuccessMessage"] = $"Ticket status updated to {newStatus}!";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }
        
        public async Task<IActionResult> FilterTickets(string status = null, string priority = null, string category = null)
        {
            try
            {
                // Get all tickets from db
                var allTickets = await _ticketsRepository.GetAllAsync();
        
                // Apply several filters with TicketFilter
                var filteredTickets = _ticketFilter.ApplyMultipleFilters(
                    allTickets, 
                    status, 
                    priority, 
                    category
                );
                
                ViewData["FilterStatus"] = status;
                ViewData["FilterPriority"] = priority;
                ViewData["FilterCategory"] = category;
                ViewData["TotalTickets"] = allTickets.Count;
                ViewData["FilteredCount"] = filteredTickets.Count;
        
                return View("Index", filteredTickets);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("Index", new List<Ticket>());
            }
        }

        // GET: /Ticket/MyTickets?employeeId=5 - tickets created by employee
        public async Task<IActionResult> MyTickets(int employeeId)
        {
            try
            {
                var tickets = await _ticketsRepository.GetByCreatorAsync(employeeId);
                ViewData["EmployeeId"] = employeeId;
                return View("Index", tickets);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("Index", new List<Ticket>());
            }
        }

        // GET: /Ticket/AssignedToMe?employeeId=2 - tickets assigned to employee
        public async Task<IActionResult> AssignedToMe(int employeeId)
        {
            try
            {
                var tickets = await _ticketsRepository.GetByAssigneeAsync(employeeId);
                ViewData["EmployeeId"] = employeeId;
                return View("Index", tickets);
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("Index", new List<Ticket>());
            }
        }
    }
