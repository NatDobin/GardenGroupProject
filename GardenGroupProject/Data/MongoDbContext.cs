using GardenGroupProject.Models;
using MongoDB.Driver;

namespace GardenGroupProject.Data;

public class MongoDbContext
{
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            // Читаем connection string из appsettings.json
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        // Коллекции
        public IMongoCollection<Employee> Employees => 
            _database.GetCollection<Employee>("employees");

        public IMongoCollection<Ticket> Tickets => 
            _database.GetCollection<Ticket>("tickets");
}