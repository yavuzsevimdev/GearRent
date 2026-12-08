using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GearRent.Web.Entities
{
    public class ActivityLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string ActivityType { get; set; }

        public string ActorUserId { get; set; }

        public string ActorName { get; set; }

        public string CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string RentalId { get; set; }

        public string EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public int? Quantity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
