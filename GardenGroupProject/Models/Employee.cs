using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GardenGroupProject.Models;

public class Employee
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonElement("employeeId")]
    public int EmployeeId { get; set; }

    [BsonElement("firstName")]
    public string FirstName { get; set; }

    [BsonElement("lastName")]
    public string LastName { get; set; }

    [BsonElement("email")]
    public string Email { get; set; }

    [BsonElement("passwordHash")]
    public string PasswordHash { get; set; }

    [BsonElement("role")]  // "employee" or "service_desk"
    public string Role { get; set; } 

    [BsonElement("branch")]
    public string Branch { get; set; }

    [BsonElement("department")]
    public string Department { get; set; }

    [BsonElement("phone")]
    public string Phone { get; set; }

    [BsonElement("createdAt")] // when employee user was created
    public DateTime CreatedAt { get; set; }

    [BsonElement("updatedAt")] // // when employee user was updated
    public DateTime UpdatedAt { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
}