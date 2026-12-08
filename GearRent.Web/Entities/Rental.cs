using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Entities
{
    public class Rental
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string EquipmentId { get; set; }

        // ASP.NET Core Identity kullanıcı ID'si
        public string UserId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // Talep oluşturulduğu andaki günlük fiyat
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal DailyPrice { get; set; }

        // Talep oluşturulduğu andaki toplam fiyat
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }

        [BsonRepresentation(BsonType.String)]
        public RentalStatus Status { get; set; } = RentalStatus.Pending;

        public DateTime RequestDate { get; set; }

        public string? AdminNote { get; set; }

        public DateTime? CancellationDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }
}