using AutoMapper;
using DemoApplication.BAL.Interfaces;
using DemoApplication.DAL.Entities;
using DemoApplication.DAL.Repository;
using DemoApplication.Model.DTOs;

namespace DemoApplication.BAL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repo;
        private readonly IMapper _mapper;

        public CategoryService(IGenericRepository<Category> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(i => _mapper.Map<CategoryDto>(i));
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<CategoryDto>(item);
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var entity = new Category { Id = Guid.NewGuid(), Name = dto.Name, Description = dto.Description };
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(entity);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
