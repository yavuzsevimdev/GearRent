using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GearRent.Web.Entities
{
    public class Equipment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal DailyPrice { get; set; }

        public int StockQuantity { get; set; }

        public List<string> Images { get; set; } = new();

        public Dictionary<string, string> Specifications { get; set; } = new();

        public bool IsActive { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
