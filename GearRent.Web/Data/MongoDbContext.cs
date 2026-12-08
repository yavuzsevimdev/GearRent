using GearRent.Web.Entities;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GearRent.Web.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            _database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<Category> Categories =>
            _database.GetCollection<Category>("Categories");

        public IMongoCollection<Equipment> Equipments =>
            _database.GetCollection<Equipment>("Equipments");

        public IMongoCollection<Rental> Rentals =>
            _database.GetCollection<Rental>("Rentals");

        public IMongoCollection<ActivityLog> ActivityLogs =>
            _database.GetCollection<ActivityLog>("ActivityLogs");

        public IMongoCollection<UserMessage> UserMessages =>
            _database.GetCollection<UserMessage>("UserMessages");

        public IMongoCollection<Review> Reviews =>
            _database.GetCollection<Review>("Reviews");
    }
}
