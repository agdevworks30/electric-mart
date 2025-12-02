using DemoApplication.Model.DTOs;

namespace DemoApplication.BAL.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<ProductDto> CreateAsync(CreateProductDto dto);
        Task<bool> UpdateAsync(Guid id, UpdateProductDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<ProductDto>> GetByCategoryAsync(Guid categoryId);
        Task<IEnumerable<CategoryWithProductsDto>> GetCategoriesWithProductsAsync();
    }
}
