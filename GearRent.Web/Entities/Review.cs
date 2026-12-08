using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GearRent.Web.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Subject { get; set; }

        public string Message { get; set; }

        public int Rating { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
