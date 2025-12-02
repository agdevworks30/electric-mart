using AutoMapper;
using DemoApplication.BAL.Interfaces;
using DemoApplication.DAL.Entities;
using DemoApplication.DAL.Repository;
using DemoApplication.Model.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DemoApplication.BAL.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IMapper _mapper;

        public ProductService(IGenericRepository<Product> productRepo,
                              IGenericRepository<Category> categoryRepo,
                              IMapper mapper)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var items = await _productRepo.GetAllAsync();
            return items.Select(_mapper.Map<ProductDto>);
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var item = await _productRepo.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<ProductDto>(item);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            // ensure category exists
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null) throw new KeyNotFoundException("Category not found");

            var entity = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId,
                ImagePath = null // will be set after file upload if provided
            };
            await _productRepo.AddAsync(entity);
            await _productRepo.SaveChangesAsync();
            return _mapper.Map<ProductDto>(entity);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateProductDto dto)
        {
            var entity = await _productRepo.GetByIdAsync(id);
            if (entity == null) return false;

            // validate category
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null) return false;

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.Quantity = dto.Quantity;
            entity.CategoryId = dto.CategoryId;
            // ImagePath handled separately if file is uploaded
            _productRepo.Update(entity);
            await _productRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _productRepo.GetByIdAsync(id);
            if (entity == null) return false;
            _productRepo.Delete(entity);
            await _productRepo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(Guid categoryId)
        {
            var items = await _productRepo.FindAsync(p => p.CategoryId == categoryId);
            return items.Select(_mapper.Map<ProductDto>);
        }

        public async Task<IEnumerable<CategoryWithProductsDto>> GetCategoriesWithProductsAsync()
        {
            // need products included
            // Use direct context via repo pattern limitation: create projection from categories
            var categories = await _categoryRepo.FindAsync(c => true);
            var result = new List<CategoryWithProductsDto>();
            foreach (var c in categories)
            {
                var dto = _mapper.Map<CategoryWithProductsDto>(c);
                var products = await _productRepo.FindAsync(p => p.CategoryId == c.Id);
                dto.Products = products.Select(_mapper.Map<ProductDto>).ToList();
                result.Add(dto);
            }
            return result;
        }
    }
}
