using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GearRent.Web.Entities
{
    public class UserMessage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string Subject { get; set; }

        public string Category { get; set; }

        public string Message { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
