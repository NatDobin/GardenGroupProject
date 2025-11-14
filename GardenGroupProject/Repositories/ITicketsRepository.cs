using GardenGroupProject.Models;

namespace GardenGroupProject.Repositories;

public interface ITicketsRepository
{
    // CREATE
    Task CreateAsync(Ticket ticket);
        
    // READ
    Task<List<Ticket>> GetAllAsync();
    Task<Ticket> GetByIdAsync(string id);
    Task<List<Ticket>> GetByCreatorAsync(int employeeId);
    Task<List<Ticket>> GetByAssigneeAsync(int employeeId);
    Task<List<Ticket>> GetByStatusAsync(string status);
    Task<List<Ticket>> GetByPriorityAsync(string priority);
        
    // UPDATE
    Task UpdateAsync(string id, Ticket ticket);
    Task UpdateStatusAsync(string id, string newStatus, int changedByEmployeeId);
    Task AssignTicketAsync(string ticketId, int assigneeEmployeeId);
        
    // DELETE
    Task DeleteAsync(string id);
    
}