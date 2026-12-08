using GearRent.Web.Areas.Admin.Models.Dashboard;
using GearRent.Web.Data;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace GearRent.Web.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly MongoDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IActivityLogService _activityLogService;

        public DashboardService(MongoDbContext context, UserManager<AppUser> userManager, IActivityLogService activityLogService)
        {
            _context = context;
            _userManager = userManager;
            _activityLogService = activityLogService;
        }

        public async Task<DashboardKpiViewModel> GetKpiCardsAsync(DashboardFilterViewModel filter)
        {
            // Seçilen tarih aralığı
            var startDate = filter.StartDate.Date;
            var endDate = filter.EndDate.Date;

            // Seçilen dönem dahil gün sayısı
            var periodDays = (endDate - startDate).Days + 1;

            // Önceki eşit uzunluktaki dönem
            var previousEndDate = startDate.AddDays(-1);
            var previousStartDate = previousEndDate.AddDays(-(periodDays - 1));

            // Tarih sınırlarını UTC olarak hazırla.
            var currentStartUtc = DateTime.SpecifyKind(startDate, DateTimeKind.Local).ToUniversalTime();

            var currentEndUtc = DateTime.SpecifyKind(endDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            var previousStartUtc = DateTime.SpecifyKind(previousStartDate, DateTimeKind.Local).ToUniversalTime();

            var previousEndUtc = DateTime.SpecifyKind(previousEndDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            // EQUIPMENT
            var totalEquipment = await _context.Equipments.CountDocumentsAsync(Builders<Equipment>.Filter.Empty);

            var activeEquipment = await _context.Equipments.CountDocumentsAsync(x => x.IsActive);

            var passiveEquipment = (int)(totalEquipment - activeEquipment);

            // RENTAL REQUESTS - CURRENT PERIOD
            var currentRentalFilter =
                Builders<Rental>.Filter.Gte(x => x.RequestDate, currentStartUtc) &
                Builders<Rental>.Filter.Lt(x => x.RequestDate, currentEndUtc);

            var totalRentalRequests =
                await _context.Rentals.CountDocumentsAsync(currentRentalFilter);

            // RENTAL REQUESTS - PREVIOUS PERIOD
            var previousRentalFilter =
                Builders<Rental>.Filter.Gte(x => x.RequestDate, previousStartUtc) &
                Builders<Rental>.Filter.Lt(x => x.RequestDate, previousEndUtc);

            var previousPeriodRentalRequests =
                await _context.Rentals.CountDocumentsAsync(previousRentalFilter);

            // APPROVED RENTAL VALUE - CURRENT PERIOD
            var currentApprovedFilter =
                currentRentalFilter &
                Builders<Rental>.Filter.Eq(x => x.Status, RentalStatus.Approved);

            var currentApprovedRentals =
                await _context.Rentals.Find(currentApprovedFilter).ToListAsync();

            var approvedRentalValue =
                currentApprovedRentals.Sum(x => x.TotalPrice);

            // APPROVED RENTAL VALUE - PREVIOUS PERIOD
            var previousApprovedFilter =
                previousRentalFilter &
                Builders<Rental>.Filter.Eq(x => x.Status, RentalStatus.Approved);

            var previousApprovedRentals =
                await _context.Rentals.Find(previousApprovedFilter).ToListAsync();

            var previousPeriodApprovedRentalValue =
                previousApprovedRentals.Sum(x => x.TotalPrice);

            // TOTAL CUSTOMERS
            var customers = await _userManager.GetUsersInRoleAsync("User");

            var totalCustomers = customers.Count;

            var newCustomers = customers.Count(x =>
                x.CreatedDate >= currentStartUtc &&
                x.CreatedDate < currentEndUtc);

            // PENDING APPROVALS - CURRENT QUEUE
            var pendingApprovals =
                await _context.Rentals.CountDocumentsAsync(x => x.Status == RentalStatus.Pending);

            var rentalRequestsChangePercentage = previousPeriodRentalRequests == 0
            ? 0
            : ((decimal)(totalRentalRequests - previousPeriodRentalRequests)
                / previousPeriodRentalRequests) * 100;

            var approvedRentalValueChangePercentage =
                previousPeriodApprovedRentalValue == 0
                    ? 0
                    : ((approvedRentalValue - previousPeriodApprovedRentalValue)
                        / previousPeriodApprovedRentalValue) * 100;

            return new DashboardKpiViewModel
            {
                TotalEquipment = (int)totalEquipment,
                ActiveEquipment = (int)activeEquipment,
                PassiveEquipment = passiveEquipment,

                TotalRentalRequests = (int)totalRentalRequests,
                PreviousPeriodRentalRequests = (int)previousPeriodRentalRequests,

                TotalCustomers = totalCustomers,
                NewCustomers = newCustomers,

                ApprovedRentalValue = approvedRentalValue,
                PreviousPeriodApprovedRentalValue = previousPeriodApprovedRentalValue,

                PendingApprovals = (int)pendingApprovals,

                RentalRequestsChangePercentage = rentalRequestsChangePercentage,

                ApprovedRentalValueChangePercentage = approvedRentalValueChangePercentage,
            };
        }


        public async Task<RentalAnalyticsViewModel> GetRentalAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly")
        {
            var startDate = filter.StartDate.Date;
            var endDate = filter.EndDate.Date;

            var periodDays = (endDate - startDate).Days + 1;

            var previousEndDate = startDate.AddDays(-1);
            var previousStartDate = previousEndDate.AddDays(-(periodDays - 1));

            var currentStartUtc = DateTime.SpecifyKind(
                startDate, DateTimeKind.Local).ToUniversalTime();

            var currentEndUtc = DateTime.SpecifyKind(
                endDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            var previousStartUtc = DateTime.SpecifyKind(
                previousStartDate, DateTimeKind.Local).ToUniversalTime();

            var previousEndUtc = DateTime.SpecifyKind(
                previousEndDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            // Mevcut dönem kiralama kayıtları
            var currentFilter =
                Builders<Rental>.Filter.Gte(x => x.RequestDate, currentStartUtc) &
                Builders<Rental>.Filter.Lt(x => x.RequestDate, currentEndUtc);

            var currentRentals = await _context.Rentals
                .Find(currentFilter)
                .ToListAsync();

            // Önceki dönem kiralama kayıtları
            var previousFilter =
                Builders<Rental>.Filter.Gte(x => x.RequestDate, previousStartUtc) &
                Builders<Rental>.Filter.Lt(x => x.RequestDate, previousEndUtc);

            var previousRentals = await _context.Rentals
                .Find(previousFilter)
                .ToListAsync();

            // Durum dağılımı
            var result = new RentalAnalyticsViewModel
            {
                TotalRequests = currentRentals.Count,

                ApprovedCount = currentRentals.Count(
                    x => x.Status == RentalStatus.Approved),

                CompletedCount = currentRentals.Count(
                    x => x.Status == RentalStatus.Completed),

                PendingCount = currentRentals.Count(
                    x => x.Status == RentalStatus.Pending),

                RejectedCount = currentRentals.Count(
                    x => x.Status == RentalStatus.Rejected),

                CancelledCount = currentRentals.Count(
                    x => x.Status == RentalStatus.Cancelled)
            };

            // Gruplama türünü kontrol et
            grouping = grouping?.ToLowerInvariant() switch
            {
                "daily" => "daily",
                "monthly" => "monthly",
                _ => "weekly"
            };

            // Grafik gruplarını oluştur
            var groups = new List<(DateTime Start, DateTime End, string Label)>();

            var cursor = startDate;

            while (cursor <= endDate)
            {
                DateTime groupStart;
                DateTime groupEnd;

                if (grouping == "daily")
                {
                    groupStart = cursor;
                    groupEnd = cursor;
                }
                else if (grouping == "monthly")
                {
                    groupStart = new DateTime(cursor.Year, cursor.Month, 1);

                    groupEnd = new DateTime(
                        cursor.Year,
                        cursor.Month,
                        DateTime.DaysInMonth(cursor.Year, cursor.Month));

                    if (groupEnd > endDate)
                        groupEnd = endDate;
                }
                else
                {
                    // Pazartesi başlangıçlı haftalar
                    int daysSinceMonday =
                        ((int)cursor.DayOfWeek + 6) % 7;

                    groupStart = cursor;

                    groupEnd = cursor.AddDays(6 - daysSinceMonday);

                    if (groupEnd > endDate)
                        groupEnd = endDate;
                }

                string label = grouping switch
                {
                    "daily" => groupStart.ToString("dd MMM"),

                    "monthly" => groupStart.ToString("MMM yyyy"),

                    _ => groupStart.ToString("dd MMM")
                };

                groups.Add((groupStart, groupEnd, label));

                cursor = groupEnd.AddDays(1);
            }

            // Grafik verilerini hesapla
            foreach (var group in groups)
            {
                var groupStartUtc = DateTime.SpecifyKind(
                    group.Start, DateTimeKind.Local).ToUniversalTime();

                var groupEndUtc = DateTime.SpecifyKind(
                    group.End.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                var totalRequests = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc);

                var approvedCount = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc &&
                    x.Status == RentalStatus.Approved);

                var pendingCount = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc &&
                    x.Status == RentalStatus.Pending);

                var rejectedCount = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc &&
                    x.Status == RentalStatus.Rejected);

                var cancelledCount = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc &&
                    x.Status == RentalStatus.Cancelled);

                var completedCount = currentRentals.Count(x =>
                    x.RequestDate >= groupStartUtc &&
                    x.RequestDate < groupEndUtc &&
                    x.Status == RentalStatus.Completed);

                // Önceki dönemin karşılık gelen zaman aralığı
                var offset = (group.Start - startDate).Days;

                var previousGroupStart = previousStartDate.AddDays(offset);
                var previousGroupEnd = group.End.AddDays(
                    -(startDate - previousStartDate).Days);

                var previousGroupStartUtc = DateTime.SpecifyKind(
                    previousGroupStart, DateTimeKind.Local).ToUniversalTime();

                var previousGroupEndUtc = DateTime.SpecifyKind(
                    previousGroupEnd.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                var previousRequests = previousRentals.Count(x =>
                    x.RequestDate >= previousGroupStartUtc &&
                    x.RequestDate < previousGroupEndUtc);

                result.TrendData.Add(new RentalTrendItemViewModel
                {
                    Label = group.Label,

                    TotalRequests = totalRequests,
                    ApprovedCount = approvedCount,
                    PendingCount = pendingCount,
                    RejectedCount = rejectedCount,
                    CancelledCount = cancelledCount,
                    CompletedCount = completedCount,

                    PreviousPeriodRequests = previousRequests
                });
            }
            result.Grouping = grouping;
            return result;
        }

        public async Task<FinancialAnalyticsViewModel> GetFinancialAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly")
        {
            // TARİH ARALIĞI
            var startDate = filter.StartDate.Date;
            var endDate = filter.EndDate.Date;

            var periodDays = (endDate - startDate).Days + 1;

            var previousStartDate = startDate.AddDays(-periodDays);

            var currentStartUtc = DateTime.SpecifyKind(
                startDate, DateTimeKind.Local).ToUniversalTime();

            var currentEndUtc = DateTime.SpecifyKind(
                endDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            var previousStartUtc = DateTime.SpecifyKind(
                previousStartDate, DateTimeKind.Local).ToUniversalTime();

            var previousEndUtc = DateTime.SpecifyKind(
                startDate, DateTimeKind.Local).ToUniversalTime();


            // GRUPLAMA TÜRÜ
            grouping = grouping?.ToLowerInvariant() switch
            {
                "daily" => "daily",
                "monthly" => "monthly",
                _ => "weekly"
            };


            // MEVCUT DÖNEM KİRALAMALARI
            var currentRentals = await _context.Rentals
                .Find(
                    Builders<Rental>.Filter.Gte(x => x.RequestDate, currentStartUtc) &
                    Builders<Rental>.Filter.Lt(x => x.RequestDate, currentEndUtc))
                .ToListAsync();


            // ÖNCEKİ DÖNEM KİRALAMALARI
            var previousRentals = await _context.Rentals
                .Find(
                    Builders<Rental>.Filter.Gte(x => x.RequestDate, previousStartUtc) &
                    Builders<Rental>.Filter.Lt(x => x.RequestDate, previousEndUtc))
                .ToListAsync();


            // FİNANSAL KAYITLAR
            var approvedRentals = currentRentals
                .Where(x => x.Status == RentalStatus.Approved)
                .ToList();

            var completedRentals = currentRentals
                .Where(x => x.Status == RentalStatus.Completed)
                .ToList();

            var previousApprovedRentals = previousRentals
                .Where(x => x.Status == RentalStatus.Approved)
                .ToList();


            // KPI HESAPLAMALARI
            var totalApprovedRentalValue =
                approvedRentals.Sum(x => x.TotalPrice);

            var averageRentalRequestValue = approvedRentals.Count == 0
                ? 0
                : totalApprovedRentalValue / approvedRentals.Count;

            var highestValueRental = approvedRentals
                .OrderByDescending(x => x.TotalPrice)
                .FirstOrDefault();

            var completedRentalValue =
                completedRentals.Sum(x => x.TotalPrice);


            // EKİPMAN VE KATEGORİ VERİLERİ
            var equipments = await _context.Equipments
                .Find(Builders<Equipment>.Filter.Empty)
                .ToListAsync();

            var categories = await _context.Categories
                .Find(Builders<Category>.Filter.Empty)
                .ToListAsync();

            var equipmentDictionary = equipments
                .ToDictionary(x => x.Id, x => x);

            var categoryDictionary = categories
                .ToDictionary(x => x.Id, x => x.Name);


            // KATEGORİ BAZLI GELİR
            var categoryValues = approvedRentals
                .Where(x => equipmentDictionary.ContainsKey(x.EquipmentId))
                .GroupBy(x =>
                    equipmentDictionary[x.EquipmentId].CategoryId)
                .Select(group =>
                {
                    var categoryId = group.Key;

                    var categoryName =
                        categoryDictionary.TryGetValue(categoryId, out var name)
                            ? name
                            : "Unknown Category";

                    return new CategoryRentalValueViewModel
                    {
                        CategoryId = categoryId,
                        CategoryName = categoryName,
                        ApprovedRentalValue = group.Sum(x => x.TotalPrice)
                    };
                })
                .OrderByDescending(x => x.ApprovedRentalValue)
                .ToList();


            // KATEGORİ GELİR YÜZDELERİ
            foreach (var category in categoryValues)
            {
                category.Percentage = totalApprovedRentalValue == 0
                    ? 0
                    : category.ApprovedRentalValue /
                      totalApprovedRentalValue * 100;
            }


            // EN ÇOK GELİR GETİREN EKİPMANLAR
            var topEquipment = approvedRentals
                .Where(x => equipmentDictionary.ContainsKey(x.EquipmentId))
                .GroupBy(x => x.EquipmentId)
                .Select(group =>
                {
                    var equipment = equipmentDictionary[group.Key];

                    var categoryName =
                        categoryDictionary.TryGetValue(
                            equipment.CategoryId, out var name)
                            ? name
                            : "Unknown Category";

                    return new TopRevenueEquipmentViewModel
                    {
                        EquipmentId = equipment.Id,
                        EquipmentName = equipment.Name,
                        CategoryName = categoryName,
                        ApprovedRentalCount = group.Count(),
                        ApprovedRentalValue = group.Sum(x => x.TotalPrice)
                    };
                })
                .OrderByDescending(x => x.ApprovedRentalValue)
                .Take(3)
                .ToList();


            // GRAFİK GRUPLARINI OLUŞTUR
            var groups = new List<(DateTime Start, DateTime End, string Label)>();

            var cursor = startDate;

            while (cursor <= endDate)
            {
                DateTime groupStart;
                DateTime groupEnd;

                if (grouping == "daily")
                {
                    groupStart = cursor;
                    groupEnd = cursor;
                }
                else if (grouping == "monthly")
                {
                    groupStart = new DateTime(cursor.Year, cursor.Month, 1);

                    groupEnd = new DateTime(
                        cursor.Year,
                        cursor.Month,
                        DateTime.DaysInMonth(cursor.Year, cursor.Month));

                    if (groupEnd > endDate)
                        groupEnd = endDate;
                }
                else
                {
                    int daysSinceMonday =
                        ((int)cursor.DayOfWeek + 6) % 7;

                    groupStart = cursor;

                    groupEnd = cursor.AddDays(6 - daysSinceMonday);

                    if (groupEnd > endDate)
                        groupEnd = endDate;
                }

                var label = grouping switch
                {
                    "daily" => groupStart.ToString("dd MMM"),
                    "monthly" => groupStart.ToString("MMM yyyy"),
                    _ => groupStart.ToString("dd MMM")
                };

                groups.Add((groupStart, groupEnd, label));

                cursor = groupEnd.AddDays(1);
            }


            // GRAFİK VERİLERİNİ HESAPLA
            var trendData = new List<FinancialTrendItemViewModel>();

            foreach (var group in groups)
            {
                var groupStartUtc = DateTime.SpecifyKind(
                    group.Start, DateTimeKind.Local).ToUniversalTime();

                var groupEndUtc = DateTime.SpecifyKind(
                    group.End.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                var approvedValue = approvedRentals
                    .Where(x =>
                        x.RequestDate >= groupStartUtc &&
                        x.RequestDate < groupEndUtc)
                    .Sum(x => x.TotalPrice);


                // Önceki dönemin karşılık gelen tarih aralığı
                var offset = (group.Start - startDate).Days;

                var previousGroupStart = previousStartDate.AddDays(offset);
                var previousGroupEnd = previousGroupStart.AddDays(
                    (group.End - group.Start).Days);

                var previousGroupStartUtc = DateTime.SpecifyKind(
                    previousGroupStart, DateTimeKind.Local).ToUniversalTime();

                var previousGroupEndUtc = DateTime.SpecifyKind(
                    previousGroupEnd.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                var previousValue = previousApprovedRentals
                    .Where(x =>
                        x.RequestDate >= previousGroupStartUtc &&
                        x.RequestDate < previousGroupEndUtc)
                    .Sum(x => x.TotalPrice);

                trendData.Add(new FinancialTrendItemViewModel
                {
                    Label = group.Label,
                    ApprovedRentalValue = approvedValue,
                    PreviousPeriodValue = previousValue
                });
            }


            // SONUÇ
            return new FinancialAnalyticsViewModel
            {
                TotalApprovedRentalValue = totalApprovedRentalValue,

                AverageRentalRequestValue = averageRentalRequestValue,

                HighestValueRentalRequest = highestValueRental?.TotalPrice ?? 0,

                HighestValueRentalRequestId = highestValueRental?.Id,

                HighestValueRentalDuration = highestValueRental == null
                    ? 0
                    : (highestValueRental.EndDate.Date -
                       highestValueRental.StartDate.Date).Days + 1,

                CompletedRentalValue = completedRentalValue,

                CompletedRentalCount = completedRentals.Count,

                TrendData = trendData,

                CategoryValues = categoryValues,

                TopEquipment = topEquipment,

                Grouping = grouping
            };
        }


        public async Task<EquipmentInventoryAnalyticsViewModel> GetEquipmentInventoryAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly")
        {
            // TARİH ARALIĞI
            var startDate = filter.StartDate.Date;
            var endDate = filter.EndDate.Date;

            var currentStartUtc = DateTime.SpecifyKind(
                startDate, DateTimeKind.Local).ToUniversalTime();

            var currentEndUtc = DateTime.SpecifyKind(
                endDate.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            var today = DateTime.Today;

            var todayStartUtc = DateTime.SpecifyKind(
                today, DateTimeKind.Local).ToUniversalTime();

            var tomorrowStartUtc = DateTime.SpecifyKind(
                today.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            DateTime ToLocalDate(DateTime utcDate)
            {
                return DateTime.SpecifyKind(
                    utcDate, DateTimeKind.Utc)
                    .ToLocalTime()
                    .Date;
            }

            // GRUPLAMA
            grouping = grouping?.ToLowerInvariant() switch
            {
                "daily" => "daily",
                "monthly" => "monthly",
                _ => "weekly"
            };

            // EKİPMAN VE KATEGORİLER
            var equipments = await _context.Equipments
                .Find(x => x.IsActive)
                .ToListAsync();

            var categories = await _context.Categories
                .Find(Builders<Category>.Filter.Empty)
                .ToListAsync();

            var equipmentDictionary = equipments
                .ToDictionary(x => x.Id, x => x);

            var categoryDictionary = categories
                .ToDictionary(x => x.Id, x => x.Name);

            var equipmentIds = equipments
                .Select(x => x.Id)
                .ToHashSet();

            // STOK ÖZETİ
            var totalEquipment = equipments.Count;

            var totalStockQuantity = equipments.Sum(x => x.StockQuantity);

            var lowStockCount = equipments.Count(x =>
                x.StockQuantity > 0 && x.StockQuantity <= 2);

            var outOfStockCount = equipments.Count(x =>
                x.StockQuantity == 0);

            // SEÇİLEN DÖNEMLE KESİŞEN GERÇEK KİRALAMALAR
            var rentalFilter =
                Builders<Rental>.Filter.Lt(x => x.StartDate, currentEndUtc) &
                Builders<Rental>.Filter.Gte(x => x.EndDate, currentStartUtc) &
                Builders<Rental>.Filter.In(
                    x => x.Status,
                    new[] { RentalStatus.Approved, RentalStatus.Completed });

            var rentals = await _context.Rentals
                .Find(rentalFilter)
                .ToListAsync();

            // KULLANIM ORANI: STOK-GÜN
            decimal totalCapacityDays =
                totalStockQuantity * ((endDate - startDate).Days + 1);

            decimal usedStockDays = 0;

            foreach (var rental in rentals)
            {
                if (!equipmentIds.Contains(rental.EquipmentId))
                    continue;

                var rentalStart = ToLocalDate(rental.StartDate);
                var rentalEnd = ToLocalDate(rental.EndDate);

                var overlapStart = rentalStart > startDate
                    ? rentalStart
                    : startDate;

                var overlapEnd = rentalEnd < endDate
                    ? rentalEnd
                    : endDate;

                if (overlapStart > overlapEnd)
                    continue;

                var rentedDays = (overlapEnd - overlapStart).Days + 1;

                usedStockDays += rentedDays * rental.Quantity;
            }

            var utilizationRate = totalCapacityDays == 0
                ? 0
                : usedStockDays / totalCapacityDays * 100;

            // KATEGORİ DAĞILIMI
            var categoryDistribution = equipments
                .GroupBy(x => x.CategoryId)
                .Select(group =>
                {
                    var categoryId = group.Key;

                    var categoryName =
                        categoryDictionary.TryGetValue(categoryId, out var name)
                            ? name
                            : "Unknown Category";

                    return new CategoryEquipmentDistributionViewModel
                    {
                        CategoryId = categoryId,
                        CategoryName = categoryName,
                        EquipmentCount = group.Count(),

                        Percentage = totalEquipment == 0
                            ? 0
                            : (decimal)group.Count() / totalEquipment * 100
                    };
                })
                .OrderByDescending(x => x.EquipmentCount)
                .ToList();

            // KİRALAMA PERFORMANSI
            var rentalPerformance = equipments
                .Select(equipment =>
                {
                    var equipmentRentals = rentals
                        .Where(x => x.EquipmentId == equipment.Id)
                        .ToList();

                    var totalRentalDays = 0;

                    foreach (var rental in equipmentRentals)
                    {
                        var rentalStart = ToLocalDate(rental.StartDate);
                        var rentalEnd = ToLocalDate(rental.EndDate);

                        var overlapStart = rentalStart > startDate
                            ? rentalStart
                            : startDate;

                        var overlapEnd = rentalEnd < endDate
                            ? rentalEnd
                            : endDate;

                        if (overlapStart <= overlapEnd)
                        {
                            totalRentalDays +=
                                (overlapEnd - overlapStart).Days + 1;
                        }
                    }

                    return new EquipmentRentalPerformanceViewModel
                    {
                        EquipmentId = equipment.Id,
                        EquipmentName = equipment.Name,
                        RentalCount = equipmentRentals.Count,
                        TotalRentalDays = totalRentalDays
                    };
                })
                .ToList();

            var mostRentedEquipment = rentalPerformance
                .Where(x => x.RentalCount > 0)
                .OrderByDescending(x => x.RentalCount)
                .ThenByDescending(x => x.TotalRentalDays)
                .Take(3)
                .ToList();

            var leastRentedEquipment = rentalPerformance
                .OrderBy(x => x.RentalCount)
                .ThenBy(x => x.TotalRentalDays)
                .Take(2)
                .ToList();

            // BUGÜNKÜ MÜSAİT STOK
            var todayApprovedRentals = await _context.Rentals
                .Find(
                    Builders<Rental>.Filter.Eq(
                        x => x.Status, RentalStatus.Approved) &
                    Builders<Rental>.Filter.Lt(
                        x => x.StartDate, tomorrowStartUtc) &
                    Builders<Rental>.Filter.Gte(
                        x => x.EndDate, todayStartUtc))
                .ToListAsync();

            var reservedQuantities = todayApprovedRentals
                .Where(x => equipmentIds.Contains(x.EquipmentId))
                .GroupBy(x => x.EquipmentId)
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(x => x.Quantity));

            // KRİTİK STOK UYARILARI
            var stockAlerts = equipments
                .Where(x => x.StockQuantity <= 2)
                .Select(equipment =>
                {
                    var reservedQuantity =
                        reservedQuantities.TryGetValue(
                            equipment.Id, out var quantity)
                            ? quantity
                            : 0;

                    var availableStock = Math.Max(
                        0, equipment.StockQuantity - reservedQuantity);

                    var categoryName =
                        categoryDictionary.TryGetValue(
                            equipment.CategoryId, out var name)
                            ? name
                            : "Unknown Category";

                    return new EquipmentStockAlertViewModel
                    {
                        EquipmentId = equipment.Id,
                        EquipmentName = equipment.Name,
                        CategoryName = categoryName,
                        ImageUrl = equipment.Images.FirstOrDefault(),

                        TotalStock = equipment.StockQuantity,
                        AvailableStock = availableStock,

                        StockStatus = equipment.StockQuantity == 0
                            ? "Out of Stock"
                            : "Low Stock"
                    };
                })
                .OrderBy(x => x.TotalStock)
                .ThenBy(x => x.EquipmentName)
                .ToList();

            // SONUÇ
            return new EquipmentInventoryAnalyticsViewModel
            {
                UtilizationRate = Math.Round(utilizationRate, 2),
                TargetUtilizationRate = 74m,

                TotalEquipment = totalEquipment,
                TotalStockQuantity = totalStockQuantity,
                LowStockCount = lowStockCount,
                OutOfStockCount = outOfStockCount,

                CategoryDistribution = categoryDistribution,

                MostRentedEquipment = mostRentedEquipment,
                LeastRentedEquipment = leastRentedEquipment,

                StockAlerts = stockAlerts,

                Grouping = grouping
            };
        }


        public async Task<CustomerAnalyticsViewModel> GetCustomerAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly")
        {
            // 1. Get all registered customers
            var customers = await _userManager.GetUsersInRoleAsync("User");

            // 2. Get all rental records
            var rentals = await _context.Rentals
                .Find(_ => true)
                .ToListAsync();

            // 3. Normalize grouping
            grouping = grouping?.ToLower() switch
            {
                "daily" => "daily",
                "monthly" => "monthly",
                _ => "weekly"
            };

            var result = new CustomerAnalyticsViewModel
            {
                TotalCustomers = customers.Count,
                Grouping = grouping
            };

            // 4. Group rentals by customer
            var customerRentalGroups = rentals
                .GroupBy(r => r.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 5. Returning customers
            result.ReturningCustomers = customers.Count(customer =>
                customerRentalGroups.TryGetValue(customer.Id, out var customerRentals)
                && customerRentals.Count >= 2);

            // 6. Average requests per registered customer
            result.AverageRequestsPerCustomer = customers.Count > 0
                ? Math.Round((decimal)rentals.Count / customers.Count, 2)
                : 0;

            // 7. Customer growth - selected date range
            var startDate = DateTime.SpecifyKind(
                filter.StartDate.Date,
                DateTimeKind.Local
            ).ToUniversalTime();

            var endDate = DateTime.SpecifyKind(
                filter.EndDate.Date.AddDays(1),
                DateTimeKind.Local
            ).ToUniversalTime();

            result.NewCustomers = customers.Count(customer =>
                customer.CreatedDate >= startDate &&
                customer.CreatedDate < endDate);

            // 8. Prepare growth chart
            var growthStartDate = filter.StartDate.Date;
            var growthEndDate = filter.EndDate.Date;

            DateTime GetWeekStart(DateTime date)
            {
                var difference = ((int)date.DayOfWeek + 6) % 7;
                return date.AddDays(-difference);
            }

            var periodStarts = new List<DateTime>();

            if (grouping == "daily")
            {
                for (var date = growthStartDate;
                     date <= growthEndDate;
                     date = date.AddDays(1))
                {
                    periodStarts.Add(date);
                }
            }
            else if (grouping == "weekly")
            {
                var date = GetWeekStart(growthStartDate);
                var lastWeek = GetWeekStart(growthEndDate);

                while (date <= lastWeek)
                {
                    periodStarts.Add(date);
                    date = date.AddDays(7);
                }
            }
            else
            {
                var date = new DateTime(
                    growthStartDate.Year,
                    growthStartDate.Month,
                    1
                );

                var lastMonth = new DateTime(
                    growthEndDate.Year,
                    growthEndDate.Month,
                    1
                );

                while (date <= lastMonth)
                {
                    periodStarts.Add(date);
                    date = date.AddMonths(1);
                }
            }

            foreach (var periodStart in periodStarts)
            {
                var periodEnd = grouping switch
                {
                    "daily" => periodStart.AddDays(1),
                    "weekly" => periodStart.AddDays(7),
                    _ => periodStart.AddMonths(1)
                };

                var customerCount = customers.Count(customer =>
                {
                    var customerDate = DateTime.SpecifyKind(
                        customer.CreatedDate,
                        DateTimeKind.Utc
                    ).ToLocalTime().Date;

                    return customerDate >= periodStart &&
                           customerDate < periodEnd &&
                           customerDate >= growthStartDate &&
                           customerDate <= growthEndDate;
                });

                result.GrowthData.Add(new CustomerGrowthItemViewModel
                {
                    Date = periodStart,

                    Label = grouping switch
                    {
                        "daily" => periodStart.ToString("dd MMM"),
                        "weekly" => periodStart.ToString("dd MMM"),
                        _ => periodStart.ToString("MMM yyyy")
                    },

                    NewCustomers = customerCount
                });
            }

            // 9. Top customers - all time
            result.TopCustomers = customers
                .Select(customer =>
                {
                    customerRentalGroups.TryGetValue(
                        customer.Id,
                        out var customerRentals
                    );

                    customerRentals ??= new List<Rental>();

                    var approvedRentals = customerRentals
                        .Where(r => r.Status == RentalStatus.Approved)
                        .ToList();

                    return new TopCustomerViewModel
                    {
                        UserId = customer.Id,
                        FullName = customer.FullName,
                        Email = customer.Email ?? "",

                        TotalRequests = customerRentals.Count,

                        ApprovedRequests = approvedRentals.Count,

                        ApprovedValue = approvedRentals.Sum(r => r.TotalPrice),

                        LastRentalDate = customerRentals.Count > 0
                            ? customerRentals.Max(r => r.RequestDate)
                            : null
                    };
                })
                .Where(customer => customer.TotalRequests > 0)
                .OrderByDescending(customer => customer.TotalRequests)
                .ThenByDescending(customer => customer.ApprovedValue)
                .Take(3)
                .ToList();

            return result;
        }


        public async Task<OperationalActivityViewModel> GetOperationalActivityAsync()
        {
            // 1. Son 5 kiralama talebi
            var recentRentals = await _context.Rentals
                .Find(_ => true)
                .SortByDescending(x => x.RequestDate)
                .Limit(5)
                .ToListAsync();

            // 2. Bekleyen kiralama talepleri
            var pendingCount = (int)await _context.Rentals
                .CountDocumentsAsync(x => x.Status == RentalStatus.Pending);

            var pendingRentals = await _context.Rentals
                .Find(x => x.Status == RentalStatus.Pending)
                .SortByDescending(x => x.RequestDate)
                .Limit(3)
                .ToListAsync();

            // 3. Son 5 operasyonel aktivite
            var recentActivities = await _activityLogService
                .GetRecentActivitiesAsync(5);

            // 4. Yaklaşan onaylanmış kiralamalar
            var today = DateTime.Today;

            var todayUtc = DateTime.SpecifyKind(
                today,
                DateTimeKind.Local
            ).ToUniversalTime();

            var upcomingRentals = await _context.Rentals
                .Find(x =>
                    x.Status == RentalStatus.Approved &&
                    x.StartDate >= todayUtc)
                .SortBy(x => x.StartDate)
                .Limit(3)
                .ToListAsync();

            // 5. İlişkili kullanıcı ve ekipman ID'lerini birleştir
            var allRentals = recentRentals
                .Concat(pendingRentals)
                .Concat(upcomingRentals)
                .ToList();

            var userIds = allRentals
                .Select(x => x.UserId)
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            var equipmentIds = allRentals
                .Select(x => x.EquipmentId)
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            // 6. Kullanıcıları toplu olarak getir
            var users = userIds.Count > 0
                ? await _userManager.Users
                    .Where(x => userIds.Contains(x.Id))
                    .ToListAsync()
                : new List<AppUser>();

            // 7. Ekipmanları toplu olarak getir
            var equipments = equipmentIds.Count > 0
                ? await _context.Equipments
                    .Find(x => equipmentIds.Contains(x.Id))
                    .ToListAsync()
                : new List<Equipment>();

            // 8. Hızlı erişim için sözlükler oluştur
            var userDictionary = users.ToDictionary(x => x.Id);
            var equipmentDictionary = equipments.ToDictionary(x => x.Id);

            // 9. ViewModel oluştur
            var model = new OperationalActivityViewModel
            {
                PendingCount = pendingCount,

                RecentRentals = recentRentals.Select(rental => new RecentRentalViewModel
                {
                    RentalId = rental.Id,
                    CustomerName = userDictionary.TryGetValue(rental.UserId, out var user)
                        ? user.FullName
                        : "Bilinmeyen Kullanıcı",
                    EquipmentName = equipmentDictionary.TryGetValue(rental.EquipmentId, out var equipment)
                        ? equipment.Name
                        : "Bilinmeyen Ekipman",
                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity,
                    TotalPrice = rental.TotalPrice,
                    Status = rental.Status.ToString()
                }).ToList(),

                PendingRentals = pendingRentals.Select(rental => new PendingRentalViewModel
                {
                    RentalId = rental.Id,
                    CustomerName = userDictionary.TryGetValue(rental.UserId, out var user)
                        ? user.FullName
                        : "Bilinmeyen Kullanıcı",
                    EquipmentName = equipmentDictionary.TryGetValue(rental.EquipmentId, out var equipment)
                        ? equipment.Name
                        : "Bilinmeyen Ekipman",
                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity,
                    TotalPrice = rental.TotalPrice
                }).ToList(),

                RecentActivities = recentActivities.Select(activity => new RecentActivityViewModel
                {
                    ActivityType = activity.ActivityType,
                    ActorName = activity.ActorName,
                    CustomerName = activity.CustomerName,
                    EquipmentName = activity.EquipmentName,
                    Quantity = activity.Quantity,
                    CreatedDate = activity.CreatedDate
                }).ToList(),

                UpcomingRentals = upcomingRentals.Select(rental => new UpcomingRentalViewModel
                {
                    RentalId = rental.Id,
                    CustomerName = userDictionary.TryGetValue(rental.UserId, out var user)
                        ? user.FullName
                        : "Bilinmeyen Kullanıcı",
                    EquipmentName = equipmentDictionary.TryGetValue(rental.EquipmentId, out var equipment)
                        ? equipment.Name
                        : "Bilinmeyen Ekipman",
                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate,
                    Quantity = rental.Quantity
                }).ToList()
            };

            return model;
        }

    }
}
