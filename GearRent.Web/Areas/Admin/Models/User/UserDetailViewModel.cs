using GearRent.Web.DTOs.Rental;
using GearRent.Web.Entities;

namespace GearRent.Web.Areas.Admin.Models.User
{
    public class UserDetailViewModel
    {
        public AppUser User { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();

        public List<AdminRentalDto> Rentals { get; set; } = new();

        public List<ActivityLog> Activities { get; set; } = new();

        // Kiralama istatistikleri
        public int TotalRentals { get; set; }
        public int PendingRentals { get; set; }
        public int ApprovedRentals { get; set; }
        public int RejectedRentals { get; set; }
        public int CancelledRentals { get; set; }
        public int CompletedRentals { get; set; }

        // Ödeme değil, kiralama taleplerinin toplam tutarı
        public decimal TotalRentalAmount { get; set; }
    }
}
