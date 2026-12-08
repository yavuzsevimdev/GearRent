using AutoMapper;
using GearRent.Web.Data;
using GearRent.Web.DTOs.Common;
using GearRent.Web.DTOs.Equipment;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System.Text.RegularExpressions;

namespace GearRent.Web.Services.Concrete
{
    public class EquipmentService : IEquipmentService
    {
        private readonly MongoDbContext _context;
        private readonly IMapper _mapper;

        public EquipmentService(MongoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EquipmentListDto>> GetAllAsync()
        {
            var equipments = await _context.Equipments
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            var categories = await _context.Categories
                .Find(_ => true)
                .ToListAsync();

            var categoryDictionary = categories.ToDictionary(x => x.Id, x => x.Name);

            var result = _mapper.Map<List<EquipmentListDto>>(equipments);

            foreach (var item in result)
            {
                item.CategoryName = categoryDictionary.TryGetValue(
                    equipments.First(x => x.Id == item.Id).CategoryId,
                    out var categoryName)
                    ? categoryName
                    : "Kategori bulunamadı";
            }

            return result;
        }

        public async Task<EquipmentListDto> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz ekipman ID.");

            var equipment = await _context.Equipments
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (equipment == null)
                throw new InvalidOperationException("Ekipman bulunamadı.");

            var result = _mapper.Map<EquipmentListDto>(equipment);

            var category = await _context.Categories
                .Find(x => x.Id == equipment.CategoryId)
                .FirstOrDefaultAsync();

            result.CategoryName = category?.Name ?? "Kategori bulunamadı";

            return result;
        }

        public async Task CreateAsync(CreateEquipmentDto dto)
        {
            if (!ObjectId.TryParse(dto.CategoryId, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var category = await _context.Categories
                .Find(x => x.Id == dto.CategoryId && x.IsActive)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException(
                    "Kategori bulunamadı veya aktif değil.");

            var equipment = _mapper.Map<Equipment>(dto);

            equipment.CreatedDate = DateTime.UtcNow;

            await _context.Equipments.InsertOneAsync(equipment);
        }

        public async Task UpdateAsync(UpdateEquipmentDto dto)
        {
            if (!ObjectId.TryParse(dto.Id, out _))
                throw new ArgumentException("Geçersiz ekipman ID.");

            if (!ObjectId.TryParse(dto.CategoryId, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var equipment = await _context.Equipments
                .Find(x => x.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (equipment == null)
                throw new InvalidOperationException("Ekipman bulunamadı.");

            var category = await _context.Categories
                .Find(x => x.Id == dto.CategoryId && x.IsActive)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException(
                    "Kategori bulunamadı veya aktif değil.");

            _mapper.Map(dto, equipment);

            await _context.Equipments.ReplaceOneAsync(x => x.Id == dto.Id, equipment);
        }

        public async Task DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz ekipman ID.");

            var equipment = await _context.Equipments
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (equipment == null)
                throw new InvalidOperationException("Ekipman bulunamadı.");

            await _context.Equipments.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<List<EquipmentListDto>> GetByCategoryAsync(string categoryId)
        {
            if (!ObjectId.TryParse(categoryId, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var category = await _context.Categories
                .Find(x => x.Id == categoryId && x.IsActive)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException("Kategori bulunamadı.");

            var equipments = await _context.Equipments
                .Find(x => x.CategoryId == categoryId && x.IsActive)
                .ToListAsync();

            var result = _mapper.Map<List<EquipmentListDto>>(equipments);

            foreach (var item in result)
            {
                item.CategoryName = category.Name;
            }

            return result;
        }

        public async Task<double> GetFleetUtilizationRateAsync()
        {
            var equipments = await _context.Equipments
                .Find(x => x.IsActive)
                .ToListAsync();

            var totalStock = equipments.Sum(x => x.StockQuantity);

            if (totalStock == 0)
                return 0;

            var equipmentIds = equipments.Select(x => x.Id).ToList();

            var today = DateTime.UtcNow.Date;

            var approvedRentals = await _context.Rentals
                .Find(x =>
                    equipmentIds.Contains(x.EquipmentId) &&
                    x.Status == RentalStatus.Approved &&
                    x.StartDate < today.AddDays(1) &&
                    x.EndDate >= today)
                .ToListAsync();

            var rentedQuantity = approvedRentals.Sum(x => x.Quantity);

            return Math.Round((double)rentedQuantity / totalStock * 100, 1);
        }



        public async Task<PagedResultDto<EquipmentListDto>> GetFilteredAsync(EquipmentFilterDto filterDto)
        {
            // Pagination
            var page = Math.Max(1, filterDto.Page);
            var pageSize = Math.Clamp(filterDto.PageSize, 1, 50);

            // Rental date validation
            if (filterDto.StartDate.HasValue != filterDto.EndDate.HasValue)
            {
                throw new ArgumentException(
                    "Both start date and end date must be provided.");
            }

            if (filterDto.StartDate.HasValue && filterDto.EndDate.Value.Date < filterDto.StartDate.Value.Date)
            {
                throw new ArgumentException(
                    "End date cannot be before start date.");
            }

            // Get active category IDs
            var activeCategoryIds = await _context.Categories
                .AsQueryable()
                .Where(x => x.IsActive)
                .Select(x => x.Id)
                .ToListAsync();

            // Base query: Active equipment in active categories
            IQueryable<Equipment> query = _context.Equipments
                .AsQueryable()
                .Where(x =>
                    x.IsActive &&
                    activeCategoryIds.Contains(x.CategoryId));

            // Search filter
            if (!string.IsNullOrWhiteSpace(filterDto.Search))
            {
                var searchTerm = filterDto.Search.Trim().ToLower();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm));
            }

            // Category filter
            if (!string.IsNullOrWhiteSpace(filterDto.CategoryId))
            {
                if (!ObjectId.TryParse(filterDto.CategoryId, out _))
                    throw new ArgumentException("Geçersiz kategori ID.");

                var categoryExists = activeCategoryIds
                    .Contains(filterDto.CategoryId);

                if (!categoryExists)
                    throw new InvalidOperationException(
                        "Kategori bulunamadı veya aktif değil.");

                query = query.Where(x =>
                    x.CategoryId == filterDto.CategoryId);
            }

            // Minimum price
            if (filterDto.MinPrice.HasValue)
            {
                query = query.Where(x =>
                    x.DailyPrice >= filterDto.MinPrice.Value);
            }

            // Maximum price
            if (filterDto.MaxPrice.HasValue)
            {
                query = query.Where(x =>
                    x.DailyPrice <= filterDto.MaxPrice.Value);
            }

            // Stock filter
            if (filterDto.InStockOnly)
            {
                query = query.Where(x =>
                    x.StockQuantity > 0);
            }

            // Rental date availability filter
            if (filterDto.StartDate.HasValue && filterDto.EndDate.HasValue)
            {
                var startDate = filterDto.StartDate.Value.Date;
                var endDate = filterDto.EndDate.Value.Date;

                // Mevcut filtrelere uyan ekipmanları getir
                var candidateEquipments = await query
                    .Select(x => new
                    {
                        x.Id,
                        x.StockQuantity
                    })
                    .ToListAsync();

                var equipmentIds = candidateEquipments
                    .Select(x => x.Id)
                    .ToList();

                // Seçilen tarihlerle çakışan onaylı kiralamaları getir
                var approvedRentals = await _context.Rentals
                    .Find(x =>
                        equipmentIds.Contains(x.EquipmentId) &&
                        x.Status == RentalStatus.Approved &&
                        x.StartDate <= endDate &&
                        x.EndDate >= startDate)
                    .ToListAsync();

                // Müsait ekipman ID'lerini belirle
                var availableEquipmentIds = candidateEquipments
                    .Where(equipment =>
                    {
                        var overlappingRentals = approvedRentals
                            .Where(rental => rental.EquipmentId == equipment.Id);

                        var maxReservedQuantity = CalculateMaxReservedQuantity(
                            overlappingRentals,
                            startDate,
                            endDate);

                        var availableStock =
                            equipment.StockQuantity - maxReservedQuantity;

                        return availableStock > 0;
                    })
                    .Select(x => x.Id)
                    .ToList();

                // Yalnızca müsait ekipmanları sorguda tut
                query = query.Where(x =>
                    availableEquipmentIds.Contains(x.Id));
            }

            // Sorting
            query = filterDto.SortBy?.ToLower() switch
            {
                "price-asc" => query.OrderBy(x => x.DailyPrice),

                "price-desc" => query.OrderByDescending(x => x.DailyPrice),

                "name-asc" => query.OrderBy(x => x.Name),

                "name-desc" => query.OrderByDescending(x => x.Name),

                "newest" => query.OrderByDescending(x => x.CreatedDate),

                _ => query.OrderByDescending(x => x.CreatedDate)
            };

            // Total count before pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var equipments = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Get related categories
            var categoryIds = equipments
                .Select(x => x.CategoryId)
                .Distinct()
                .ToList();

            var categories = await _context.Categories
                .AsQueryable()
                .Where(x => categoryIds.Contains(x.Id))
                .ToListAsync();

            var categoryDictionary = categories.ToDictionary(
                x => x.Id,
                x => x.Name
            );

            // Mapping
            var result = _mapper.Map<List<EquipmentListDto>>(equipments);

            foreach (var item in result)
            {
                var equipment = equipments.First(x => x.Id == item.Id);

                item.CategoryName = categoryDictionary.TryGetValue(
                    equipment.CategoryId,
                    out var categoryName)
                        ? categoryName
                        : "Unknown Category";
            }

            return new PagedResultDto<EquipmentListDto>
            {
                Items = result,
                TotalCount = totalCount
            };
        }


        private static int CalculateMaxReservedQuantity(IEnumerable<Rental> rentals,DateTime startDate,DateTime endDate)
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

        public async Task<List<EquipmentListDto>> GetFeaturedEquipmentsAsync(int count = 4)
        {
            var equipments = await _context.Equipments
                .Find(x => x.IsActive && x.StockQuantity > 0)
                .SortByDescending(x => x.CreatedDate)
                .Limit(count)
                .ToListAsync();

            if (!equipments.Any())
                return new List<EquipmentListDto>();

            var categoryIds = equipments
                .Select(x => x.CategoryId)
                .Distinct()
                .ToList();

            var categories = await _context.Categories
                .Find(x => categoryIds.Contains(x.Id) && x.IsActive)
                .ToListAsync();

            var categoryDictionary = categories
                .ToDictionary(x => x.Id, x => x.Name);

            var result = _mapper.Map<List<EquipmentListDto>>(equipments);

            foreach (var item in result)
            {
                var equipment = equipments.First(x => x.Id == item.Id);

                item.CategoryName = categoryDictionary.TryGetValue(
                    equipment.CategoryId,
                    out var categoryName)
                        ? categoryName
                        : "Kategori bulunamadı";
            }

            return result;
        }
    }
}
