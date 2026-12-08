using AutoMapper;
using GearRent.Web.Data;
using GearRent.Web.DTOs.Category;
using GearRent.Web.DTOs.Equipment;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace GearRent.Web.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly MongoDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(MongoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CategoryListDto>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return _mapper.Map<List<CategoryListDto>>(categories);
        }

        public async Task<CategoryListDto> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var category = await _context.Categories
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException("Kategori bulunamadı.");

            return _mapper.Map<CategoryListDto>(category);
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var categoryExists = await _context.Categories
                .Find(x => x.Name.ToLower() == dto.Name.ToLower())
                .AnyAsync();

            if (categoryExists)
            {
                throw new Exception("Bu kategori adı zaten mevcut.");
            }

            var category = _mapper.Map<Category>(dto);

            category.CreatedDate = DateTime.UtcNow;

            await _context.Categories.InsertOneAsync(category);
        }

        public async Task UpdateAsync(UpdateCategoryDto dto)
        {
            if (!ObjectId.TryParse(dto.Id, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var category = await _context.Categories
                .Find(x => x.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException("Kategori bulunamadı.");

            _mapper.Map(dto, category);

            await _context.Categories.ReplaceOneAsync(x => x.Id == dto.Id, category);
        }

        public async Task DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var category = await _context.Categories
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (category == null)
                throw new InvalidOperationException("Kategori bulunamadı.");

            category.IsActive = false;

            await _context.Categories.ReplaceOneAsync(x => x.Id == id, category);
        }

        public async Task<double> GetUtilizationRateAsync(string categoryId)
        {
            var equipments = await _context.Equipments
                .Find(x => x.CategoryId == categoryId && x.IsActive)
                .ToListAsync();

            if (!equipments.Any())
                return 0;

            var totalStock = equipments.Sum(x => x.StockQuantity);

            if (totalStock == 0)
                return 0;

            var equipmentIds = equipments
                .Select(x => x.Id)
                .ToList();

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var rentalFilter =
                Builders<Rental>.Filter.In(x => x.EquipmentId, equipmentIds) &
                Builders<Rental>.Filter.Eq(x => x.Status, RentalStatus.Approved) &
                Builders<Rental>.Filter.Lt(x => x.StartDate, tomorrow) &
                Builders<Rental>.Filter.Gte(x => x.EndDate, today);

            var activeRentals = await _context.Rentals
                .Find(rentalFilter)
                .ToListAsync();

            var rentedStock = activeRentals.Sum(x => x.Quantity);

            var utilizationRate = (double)rentedStock / totalStock * 100;

            return utilizationRate;
        }

        public async Task<decimal> GetAverageDailyRateAsync(string categoryId)
        {
            var equipments = await _context.Equipments
               .Find(x => x.CategoryId == categoryId && x.IsActive)
               .ToListAsync();

            if (!equipments.Any())
                return 0;

            return equipments.Average(x => x.DailyPrice);
        }

        public async Task<List<EquipmentListDto>> GetEquipmentsByCategoryAsync(string categoryId)
        {
            var equipments = await _context.Equipments
                .Find(x => x.CategoryId == categoryId)
                .ToListAsync();

            return _mapper.Map<List<EquipmentListDto>>(equipments);
        }

        public async Task<List<CategoryEquipmentCountDto>> GetCategoriesWithEquipmentCountAsync()
        {
            // Get active categories
            var categories = await _context.Categories
                .AsQueryable()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            // Count active equipment by category
            var equipmentCounts = await _context.Equipments
                .AsQueryable()
                .Where(x => x.IsActive)
                .GroupBy(x => x.CategoryId)
                .Select(group => new
                {
                    CategoryId = group.Key,
                    Count = group.Count()
                })
                .ToListAsync();

            // Convert counts to dictionary
            var countDictionary = equipmentCounts.ToDictionary(
                x => x.CategoryId,
                x => x.Count
            );

            // Map categories and equipment counts
            var result = categories.Select(category =>
                new CategoryEquipmentCountDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    ImageUrl = category.ImageUrl,

                    EquipmentCount = countDictionary.TryGetValue(
                        category.Id,
                        out var count)
                            ? count
                            : 0
                })
                .ToList();

            return result;
        }

    }
}
