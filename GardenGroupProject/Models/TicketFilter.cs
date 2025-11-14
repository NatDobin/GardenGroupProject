namespace GardenGroupProject.Models;

public class TicketFilter
{
    public List<Ticket> FilterByStatus(List<Ticket> tickets, string status)
    {
        if (string.IsNullOrEmpty(status) || status == "All")
        {
            return tickets;
        }
        
        return tickets.Where(t => t.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    
    public List<Ticket> FilterByPriority(List<Ticket> tickets, string priority)
    {
        if (string.IsNullOrEmpty(priority) || priority == "All")
        {
            return tickets;
        }
        
        return tickets.Where(t => t.Priority.Equals(priority, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    
    public List<Ticket> FilterByCategory(List<Ticket> tickets, string category)
    {
        if (string.IsNullOrEmpty(category) || category == "All")
        {
            return tickets;
        }
        
        return tickets.Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Ticket> ApplyMultipleFilters(List<Ticket> tickets, string status = null, string priority = null, string category = null)
    {
        var filtered = tickets;
        
        if (!string.IsNullOrEmpty(status) && status != "All")
        {
            filtered = FilterByStatus(filtered, status);
        }

        if (!string.IsNullOrEmpty(priority) && priority != "All")
        {
            filtered = FilterByPriority(filtered, priority);
        }

        if (!string.IsNullOrEmpty(category) && category != "All")
        {
            filtered = FilterByCategory(filtered, category);
        }

        return filtered;
    }
}