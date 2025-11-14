using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GardenGroupProject.Models;

public class Ticket
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonElement("ticketId")]
    public int TicketId { get; set; }

    [BsonElement("ticketNumber")]
    public string TicketNumber { get; set; }

    [BsonElement("subject")]
    public string Subject { get; set; }

    [BsonElement("description")]
    public string Description { get; set; }

    [BsonElement("category")] // hardware, software, network, access
    public string Category { get; set; } 

    [BsonElement("priority")] // Low, Medium, High, Critical
    public string Priority { get; set; } 

    [BsonElement("status")] // Open, In Progress, Resolved, Closed
    public string Status { get; set; } 

    [BsonElement("createdByEmployeeId")]
    public int CreatedByEmployeeId { get; set; }

    [BsonElement("assignedToEmployeeId")]
    public int? AssignedToEmployeeId { get; set; } // nullable - может быть null

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; }

    [BsonElement("updatedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime UpdatedAt { get; set; }

    [BsonElement("resolvedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? ResolvedAt { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = new List<string>();

    [BsonElement("statusHistory")]
    public List<StatusHistoryItem> StatusHistory { get; set; } = new List<StatusHistoryItem>();
    
    public class StatusHistoryItem
    {
        [BsonElement("status")]
        public string Status { get; set; }

        [BsonElement("changedAt")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime ChangedAt { get; set; }

        [BsonElement("changedByEmployeeId")]
        public int ChangedByEmployeeId { get; set; }
    }
}