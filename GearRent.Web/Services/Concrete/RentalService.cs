using AutoMapper;
using GearRent.Web.Data;
using GearRent.Web.DTOs.Rental;
using GearRent.Web.Entities;
using GearRent.Web.Models.RentalViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GearRent.Web.Services.Concrete
{
    public class RentalService : IRentalService
    {
        private readonly MongoDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IActivityLogService _activityLogService;


        public RentalService(MongoDbContext context, UserManager<AppUser> userManager, IActivityLogService activityLogService)
        {
            _context = context;
            _userManager = userManager;
            _activityLogService = activityLogService;
        }

        public async Task CreateAsync(CreateRentalViewModel model, string userId)
        {
            // 1. Equipment ID kontrolü
            if (!ObjectId.TryParse(model.EquipmentId, out _))
                throw new ArgumentException("Invalid equipment ID.");

            // 2. Equipment kontrolü
            var equipment = await _context.Equipments
                .Find(x => x.Id == model.EquipmentId && x.IsActive)
                .FirstOrDefaultAsync();

            if (equipment == null)
                throw new InvalidOperationException("Equipment not found or inactive.");

            // 3. Tarih kontrolü
            var startDate = model.StartDate.Date;
            var endDate = model.EndDate.Date;
            var today = DateTime.UtcNow.Date;

            if (startDate < today)
                throw new InvalidOperationException("Rental start date cannot be in the past.");

            if (endDate < startDate)
                throw new InvalidOperationException("End date cannot be before start date.");

            // 4. Quantity kontrolü
            if (model.Quantity < 1)
                throw new InvalidOperationException("Quantity must be at least 1.");

            if (model.Quantity > equipment.StockQuantity)
                throw new InvalidOperationException("Requested quantity exceeds available stock.");

            // 5. Seçilen tarihlerle çakışan onaylı kiralamaları getir
            var approvedRentals = await _context.Rentals
                .Find(x =>
                    x.EquipmentId == model.EquipmentId &&
                    x.Status == RentalStatus.Approved &&
                    x.StartDate <= endDate &&
                    x.EndDate >= startDate)
                .ToListAsync();

            // 6. Seçilen tarih aralığındaki maksimum stok kullanımını hesapla
            var maxReservedQuantity = CalculateMaxReservedQuantity(
                approvedRentals,
                startDate,
                endDate);

            var availableStock = equipment.StockQuantity - maxReservedQuantity;

            if (model.Quantity > availableStock)
            {
                throw new InvalidOperationException(
                    $"Not enough equipment stock. Available stock: {availableStock}.");
            }

            // 7. Günlük ve toplam fiyat hesaplama
            var rentalDays = (endDate - startDate).Days + 1;

            var dailyPrice = equipment.DailyPrice;
            var totalPrice = dailyPrice * rentalDays * model.Quantity;

            // 8. Rental Entity oluşturma
            var rental = new Rental
            {
                EquipmentId = equipment.Id,
                UserId = userId,
                StartDate = startDate,
                EndDate = endDate,
                Quantity = model.Quantity,
                DailyPrice = dailyPrice,
                TotalPrice = totalPrice,
                Status = RentalStatus.Pending,
                RequestDate = DateTime.UtcNow
            };

            // 9. MongoDB kayıt
            await _context.Rentals.InsertOneAsync(rental);

            var customer = await _userManager.FindByIdAsync(userId);

            await _activityLogService.CreateAsync(new ActivityLog
            {
                ActivityType = "RentalCreated",

                ActorUserId = userId,
                ActorName = customer?.FullName ?? "Unknown User",

                CustomerId = userId,
                CustomerName = customer?.FullName ?? "Unknown User",

                RentalId = rental.Id,

                EquipmentId = equipment.Id,
                EquipmentName = equipment.Name,

                Quantity = rental.Quantity
            });
        }

        public async Task<List<MyRentalDto>> GetMyRentalsAsync(string userId)
        {
            // Kullanıcının kiralama kayıtlarını getir
            var rentals = await _context.Rentals
                .Find(x => x.UserId == userId)
                .SortByDescending(x => x.RequestDate)
                .ToListAsync();

            if (!rentals.Any())
                return new List<MyRentalDto>();

            // Kiralamalara ait ekipman ID'lerini al
            var equipmentIds = rentals
                .Select(x => x.EquipmentId)
                .Distinct()
                .ToList();

            // Ekipman bilgilerini getir
            var equipments = await _context.Equipments
                .Find(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            var equipmentDictionary = equipments.ToDictionary(x => x.Id);

            // Rental ve Equipment bilgilerini birleştir
            var result = rentals.Select(rental =>
            {
                equipmentDictionary.TryGetValue(
                    rental.EquipmentId,
                    out var equipment);

                return new MyRentalDto
                {
                    RentalId = rental.Id,
                    EquipmentId = rental.EquipmentId,
                    EquipmentName = equipment?.Name ?? "Equipment not found",
                    EquipmentImage = equipment?.Images?.FirstOrDefault(),
                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity,
                    DailyPrice = rental.DailyPrice,
                    TotalPrice = rental.TotalPrice,
                    Status = rental.Status,
                    RequestDate = rental.RequestDate,
                    AdminNote = rental.AdminNote
                };
            }).ToList();

            return result;
        }

        public async Task<bool> CancelMyRentalAsync(string rentalId, string userId)
        {
            var rental = await _context.Rentals
                .Find(x =>
                    x.Id == rentalId &&
                    x.UserId == userId &&
                    x.Status == RentalStatus.Pending)
                .FirstOrDefaultAsync();

            if (rental == null)
                return false;

            var update = Builders<Rental>.Update
                .Set(x => x.Status, RentalStatus.Cancelled)
                .Set(x => x.CancellationDate, DateTime.UtcNow)
                .Set(x => x.UpdatedDate, DateTime.UtcNow);

            var result = await _context.Rentals.UpdateOneAsync(
                x => x.Id == rentalId &&
                     x.UserId == userId &&
                     x.Status == RentalStatus.Pending,
                update);

            if (result.ModifiedCount == 0)
                return false;

            var customer = await _userManager.FindByIdAsync(userId);

            var equipment = await _context.Equipments
                .Find(x => x.Id == rental.EquipmentId)
                .FirstOrDefaultAsync();

            await _activityLogService.CreateAsync(new ActivityLog
            {
                ActivityType = "RentalCancelled",

                ActorUserId = userId,
                ActorName = customer?.FullName ?? "Unknown User",

                CustomerId = userId,
                CustomerName = customer?.FullName ?? "Unknown User",

                RentalId = rental.Id,

                EquipmentId = rental.EquipmentId,
                EquipmentName = equipment?.Name ?? "Equipment not found",

                Quantity = rental.Quantity
            });

            return true;
        }
        public async Task<List<AdminRentalDto>> GetAllForAdminAsync()
        {
            // MongoDB üzerinden tüm kiralamaları getir
            var rentals = await _context.Rentals
                .Find(_ => true)
                .SortByDescending(x => x.RequestDate)
                .ToListAsync();

            if (!rentals.Any())
                return new List<AdminRentalDto>();

            // Kiralamalardaki ekipman ID'lerini al
            var equipmentIds = rentals
                .Select(x => x.EquipmentId)
                .Distinct()
                .ToList();

            // MongoDB üzerinden ekipmanları getir
            var equipments = await _context.Equipments
                .Find(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            var equipmentDictionary = equipments.ToDictionary(x => x.Id);

            // Kiralama kayıtlarındaki kullanıcı ID'lerini al
            var userIds = rentals
                .Select(x => x.UserId)
                .Distinct()
                .ToList();

            // Identity üzerinden kullanıcıları getir
            var users = await _userManager.Users
                .Where(x => userIds.Contains(x.Id))
                .ToListAsync();

            var userDictionary = users.ToDictionary(x => x.Id);

            var approvedRentals = rentals
            .Where(x => x.Status == RentalStatus.Approved)
            .ToList();

            // Verileri birleştir
            var result = rentals.Select(rental =>
            {
                equipmentDictionary.TryGetValue(
                    rental.EquipmentId,
                    out var equipment);

                userDictionary.TryGetValue(
                    rental.UserId,
                    out var user);

                var overlappingRentals = approvedRentals
                .Where(a => a.Id != rental.Id
                         && a.EquipmentId == rental.EquipmentId
                         && a.StartDate <= rental.EndDate
                         && a.EndDate >= rental.StartDate)
                .ToList();

                var maxReservedQuantity = CalculateMaxReservedQuantity(
                    overlappingRentals,
                    rental.StartDate,
                    rental.EndDate);

                return new AdminRentalDto
                {
                    RentalId = rental.Id,
                    EquipmentId = rental.EquipmentId,
                    EquipmentName = equipment?.Name ?? "Equipment not found",
                    EquipmentImage = equipment?.Images?.FirstOrDefault(),

                    UserId = rental.UserId,
                    CustomerName = user?.FullName ?? "Unknown User",
                    CustomerEmail = user?.Email ?? "Unknown",

                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity,
                    DailyPrice = rental.DailyPrice,
                    TotalPrice = rental.TotalPrice,
                    Status = rental.Status,
                    RequestDate = rental.RequestDate,
                    AdminNote = rental.AdminNote,

                    StockQuantity = equipment?.StockQuantity ?? 0,

                    AvailableForPeriod = (equipment?.StockQuantity ?? 0)
                     - maxReservedQuantity,
                };
            }).ToList();

            return result;
        }

        public async Task<(bool Success, string Message)> ReviewAsync(string rentalId, RentalStatus newStatus, string? adminNote, string actorUserId)
        {
            var rental = await _context.Rentals
                .Find(x => x.Id == rentalId)
                .FirstOrDefaultAsync();

            if (rental == null)
                return (false, "Rental request not found.");

            // İzin verilen durum geçişleri
            var allowed =
                (rental.Status == RentalStatus.Pending &&
                    (newStatus == RentalStatus.Approved ||
                     newStatus == RentalStatus.Rejected)) ||
                (rental.Status == RentalStatus.Approved &&
                    newStatus == RentalStatus.Completed);

            if (!allowed)
                return (false, "This status change is not allowed.");

            if (newStatus == RentalStatus.Approved)
            {
                var equipment = await _context.Equipments
                    .Find(x => x.Id == rental.EquipmentId)
                    .FirstOrDefaultAsync();

                if (equipment == null)
                    return (false, "Equipment not found.");

                var overlapping = await _context.Rentals.Find(x =>
                        x.EquipmentId == rental.EquipmentId &&
                        x.Status == RentalStatus.Approved &&
                        x.Id != rental.Id &&
                        x.StartDate <= rental.EndDate &&
                        x.EndDate >= rental.StartDate)
                    .ToListAsync();

                var maxReservedQuantity = CalculateMaxReservedQuantity(
                    overlapping,
                    rental.StartDate,
                    rental.EndDate);

                var available = equipment.StockQuantity - maxReservedQuantity;

                if (available < rental.Quantity)
                {
                    return (false,
                        $"Not enough stock for these dates. Available stock: {available}.");
                }
            }

            var now = DateTime.UtcNow;

            var update = Builders<Rental>.Update
                .Set(x => x.Status, newStatus)
                .Set(x => x.AdminNote, adminNote)
                .Set(x => x.UpdatedDate, now);

            var result = await _context.Rentals.UpdateOneAsync(
                x => x.Id == rentalId && x.Status == rental.Status,
                update);

            if (result.ModifiedCount == 0)
            {
                return (false,
                    "The request was changed by someone else. Please refresh.");
            }

            // İşlemi gerçekleştiren admin
            var admin = await _userManager.FindByIdAsync(actorUserId);

            // Kiralama müşterisi
            var customer = await _userManager.FindByIdAsync(rental.UserId);

            // Ekipman
            var equipmentInfo = await _context.Equipments
                .Find(x => x.Id == rental.EquipmentId)
                .FirstOrDefaultAsync();

            var activityType = newStatus switch
            {
                RentalStatus.Approved => "RentalApproved",
                RentalStatus.Rejected => "RentalRejected",
                RentalStatus.Completed => "RentalCompleted",
                _ => null
            };

            if (activityType != null)
            {
                await _activityLogService.CreateAsync(new ActivityLog
                {
                    ActivityType = activityType,

                    ActorUserId = actorUserId,
                    ActorName = admin?.FullName ?? "Unknown Admin",

                    CustomerId = rental.UserId,
                    CustomerName = customer?.FullName ?? "Unknown User",

                    RentalId = rental.Id,

                    EquipmentId = rental.EquipmentId,
                    EquipmentName = equipmentInfo?.Name ?? "Equipment not found",

                    Quantity = rental.Quantity
                });
            }

            return (true, $"Request marked as {newStatus}.");
        }
        public async Task<AdminRentalDto?> GetByIdForAdminAsync(string id)
        {
            if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
                return null;

            var rental = await _context.Rentals
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (rental == null)
                return null;

            var equipment = await _context.Equipments
                .Find(x => x.Id == rental.EquipmentId)
                .FirstOrDefaultAsync();

            var user = await _userManager.FindByIdAsync(rental.UserId);

            // Bu tarihlerle çakışan onaylı kiralamaları stoktan düş
            var overlapping = await _context.Rentals
                .Find(x => x.EquipmentId == rental.EquipmentId
                        && x.Status == RentalStatus.Approved
                        && x.Id != rental.Id
                        && x.StartDate <= rental.EndDate
                        && x.EndDate >= rental.StartDate)
                .ToListAsync();

            var stock = equipment?.StockQuantity ?? 0;

            var maxReservedQuantity = CalculateMaxReservedQuantity(overlapping, rental.StartDate, rental.EndDate);

            return new AdminRentalDto
            {
                RentalId = rental.Id,
                EquipmentId = rental.EquipmentId,
                EquipmentName = equipment?.Name ?? "Equipment not found",
                EquipmentImage = equipment?.Images?.FirstOrDefault(),

                UserId = rental.UserId,
                CustomerName = user?.FullName ?? "Unknown User",
                CustomerEmail = user?.Email ?? "Unknown",

                StartDate = rental.StartDate,
                EndDate = rental.EndDate,
                Quantity = rental.Quantity,
                DailyPrice = rental.DailyPrice,
                TotalPrice = rental.TotalPrice,
                Status = rental.Status,
                RequestDate = rental.RequestDate,
                AdminNote = rental.AdminNote,

                StockQuantity = stock,
                AvailableForPeriod = stock - maxReservedQuantity,
            };
        }

        private static int CalculateMaxReservedQuantity(
    IEnumerable<Rental> rentals,
    DateTime startDate,
    DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date;

            var dailyUsage = new SortedDictionary<DateTime, int>();

            foreach (var rental in rentals)
            {
                var overlapStart = rental.StartDate.Date > startDate
                    ? rental.StartDate.Date
                    : startDate;

                var overlapEnd = rental.EndDate.Date < endDate
                    ? rental.EndDate.Date
                    : endDate;

                if (overlapStart > overlapEnd)
                    continue;

                if (!dailyUsage.ContainsKey(overlapStart))
                    dailyUsage[overlapStart] = 0;

                dailyUsage[overlapStart] += rental.Quantity;

                var releaseDate = overlapEnd.AddDays(1);

                if (!dailyUsage.ContainsKey(releaseDate))
                    dailyUsage[releaseDate] = 0;

                dailyUsage[releaseDate] -= rental.Quantity;
            }

            var currentUsage = 0;
            var maxUsage = 0;

            foreach (var usage in dailyUsage.Values)
            {
                currentUsage += usage;
                maxUsage = Math.Max(maxUsage, currentUsage);
            }

            return maxUsage;
        }

        public async Task<int> GetAvailableStockAsync(string equipmentId, DateTime startDate, DateTime endDate)
        {
            if (!ObjectId.TryParse(equipmentId, out _))
                throw new ArgumentException("Invalid equipment ID.");

            startDate = startDate.Date;
            endDate = endDate.Date;

            if (endDate < startDate)
                throw new ArgumentException("End date cannot be before start date.");

            var equipment = await _context.Equipments
                .Find(x => x.Id == equipmentId && x.IsActive)
                .FirstOrDefaultAsync();

            if (equipment == null)
                throw new InvalidOperationException("Equipment not found or inactive.");

            var approvedRentals = await _context.Rentals
                .Find(x =>
                    x.EquipmentId == equipmentId &&
                    x.Status == RentalStatus.Approved &&
                    x.StartDate <= endDate &&
                    x.EndDate >= startDate)
                .ToListAsync();

            var maxReservedQuantity = CalculateMaxReservedQuantity(
                approvedRentals,
                startDate,
                endDate);

            return Math.Max(0, equipment.StockQuantity - maxReservedQuantity);
        }

        public async Task<List<AdminRentalDto>> GetUserRentalsForAdminAsync(string userId)
        {
            var rentals = await _context.Rentals
                .Find(x => x.UserId == userId)
                .SortByDescending(x => x.RequestDate)
                .ToListAsync();

            if (!rentals.Any())
                return new List<AdminRentalDto>();

            var equipmentIds = rentals
                .Select(x => x.EquipmentId)
                .Distinct()
                .ToList();

            var equipments = await _context.Equipments
                .Find(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            var equipmentDictionary = equipments.ToDictionary(x => x.Id);

            var result = rentals.Select(rental =>
            {
                equipmentDictionary.TryGetValue(
                    rental.EquipmentId,
                    out var equipment);

                return new AdminRentalDto
                {
                    RentalId = rental.Id,
                    EquipmentId = rental.EquipmentId,
                    EquipmentName = equipment?.Name ?? "Equipment not found",
                    EquipmentImage = equipment?.Images?.FirstOrDefault(),

                    UserId = rental.UserId,
                    CustomerName = "",
                    CustomerEmail = "",

                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity,
                    DailyPrice = rental.DailyPrice,
                    TotalPrice = rental.TotalPrice,
                    Status = rental.Status,
                    RequestDate = rental.RequestDate,
                    AdminNote = rental.AdminNote,

                    StockQuantity = equipment?.StockQuantity ?? 0
                };
            }).ToList();

            return result;
        }
    }
}
