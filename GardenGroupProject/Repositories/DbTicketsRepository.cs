using GardenGroupProject.Data;
using GardenGroupProject.Models;
using MongoDB.Driver;

namespace GardenGroupProject.Repositories;

public class DbTicketsRepository : ITicketsRepository
{
    private readonly IMongoCollection<Ticket> _tickets;

    public DbTicketsRepository(MongoDbContext context)
    {
        _tickets = context.Tickets;
    }
    
    // CREATE - create new ticket
    public async Task CreateAsync(Ticket ticket)
    {
        // add first note to the statusHistory
        ticket.StatusHistory.Add(new Ticket.StatusHistoryItem
        {
            Status = ticket.Status,
            ChangedAt = ticket.CreatedAt,
            ChangedByEmployeeId = ticket.CreatedByEmployeeId
        });

        await _tickets.InsertOneAsync(ticket);
    }
    
    // READ - get all tickets
    public async Task<List<Ticket>> GetAllAsync()
    {
        return await _tickets.Find(_ => true).ToListAsync();
    }
    
    // READ - get ticket by ObjectId
    public async Task<Ticket> GetByIdAsync(string id)
    {
        return await _tickets.Find(t => t.Id == id).FirstOrDefaultAsync();
    }

    // READ - get ticket by employeeId (the one who created the ticket)
    public async Task<List<Ticket>> GetByCreatorAsync(int employeeId)
    {
        return await _tickets.Find(t => t.CreatedByEmployeeId == employeeId).ToListAsync();
    }

    // READ - get ticket by employeeId for assigned employee
    public async Task<List<Ticket>> GetByAssigneeAsync(int employeeId)
    {
        return await _tickets.Find(t => t.AssignedToEmployeeId == employeeId).ToListAsync();
    }

    // READ - get ticket by status
    public async Task<List<Ticket>> GetByStatusAsync(string status)
    {
        return await _tickets.Find(t => t.Status == status).ToListAsync();
    }

    // READ - get ticket by priority
    public async Task<List<Ticket>> GetByPriorityAsync(string priority)
    {
        return await _tickets.Find(t => t.Priority == priority).ToListAsync();
    }
    
    // UPDATE - update ticket
    public async Task UpdateAsync(string id, Ticket ticket)
    {
        ticket.UpdatedAt = DateTime.UtcNow;
        await _tickets.ReplaceOneAsync(t => t.Id == id, ticket);
    }

    // UPDATE - change ticket status (adding changes to history)
    public async Task UpdateStatusAsync(string id, string newStatus, int changedByEmployeeId)
    {
        var ticket = await GetByIdAsync(id);
            
        if (ticket != null)
        {
            ticket.Status = newStatus;
            ticket.UpdatedAt = DateTime.UtcNow;

            // adding note to the statusHistory
            ticket.StatusHistory.Add(new Ticket.StatusHistoryItem
            {
                Status = newStatus,
                ChangedAt = DateTime.UtcNow,
                ChangedByEmployeeId = changedByEmployeeId
            });

            // if status is Resolved or Closed - adding time
            if (newStatus == "Resolved" || newStatus == "Closed")
            {
                ticket.ResolvedAt = DateTime.UtcNow;
            }

            await _tickets.ReplaceOneAsync(t => t.Id == id, ticket);
        }
    }

    // UPDATE - assign ticket to employee
    public async Task AssignTicketAsync(string ticketId, int assigneeEmployeeId)
    {
        var filter = Builders<Ticket>.Filter.Eq(t => t.Id, ticketId);
        var update = Builders<Ticket>.Update
            .Set(t => t.AssignedToEmployeeId, assigneeEmployeeId)
            .Set(t => t.UpdatedAt, DateTime.UtcNow);

        await _tickets.UpdateOneAsync(filter, update);
    }

    // DELETE - delete ticket
    public async Task DeleteAsync(string id)
    {
        await _tickets.DeleteOneAsync(t => t.Id == id);
    }
}