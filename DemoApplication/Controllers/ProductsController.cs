using DemoApplication.BAL.Interfaces;
using DemoApplication.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly IWebHostEnvironment _env;

        public ProductsController(IProductService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateProductDto dto, IFormFile? image)
        {
            var created = await _service.CreateAsync(dto);
            if (image != null && image.Length > 0)
            {
                var relativePath = await SaveImageAsync(image, created.Id);
                // update product with image path
                var updateDto = new UpdateProductDto
                {
                    Name = created.Name,
                    Description = created.Description,
                    Price = created.Price,
                    Quantity = created.Quantity,
                    CategoryId = created.CategoryId
                };
                // manually set image path via a lightweight method
                await UpdateImagePath(created.Id, relativePath);
                created.ImagePath = relativePath;
            }
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(Guid id, [FromForm] UpdateProductDto dto, IFormFile? image)
        {
            var ok = await _service.UpdateAsync(id, dto);
            if (!ok) return NotFound();
            if (image != null && image.Length > 0)
            {
                var relativePath = await SaveImageAsync(image, id);
                await UpdateImagePath(id, relativePath);
            }
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpGet("by-category/{categoryId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
        {
            var items = await _service.GetByCategoryAsync(categoryId);
            return Ok(items);
        }

        [HttpGet("categories-with-products")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoriesWithProducts()
        {
            var items = await _service.GetCategoriesWithProductsAsync();
            return Ok(items);
        }

        private async Task<string> SaveImageAsync(IFormFile file, Guid productId)
        {
            var uploadsRoot = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "product-images");
            if (!Directory.Exists(uploadsRoot)) Directory.CreateDirectory(uploadsRoot);
            var fileName = productId + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsRoot, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var relative = Path.Combine("product-images", fileName).Replace("\\", "/");
            return relative;
        }

        private async Task UpdateImagePath(Guid productId, string relativePath)
        {
            // lightweight manual update (could be moved to service)
            // Using HttpContext.RequestServices to get repository
            var repoType = typeof(DemoApplication.DAL.Repository.IGenericRepository<DemoApplication.DAL.Entities.Product>);
            var repo = HttpContext.RequestServices.GetService(repoType) as DemoApplication.DAL.Repository.IGenericRepository<DemoApplication.DAL.Entities.Product>;
            if (repo == null) return;
            var entity = await repo.GetByIdAsync(productId);
            if (entity == null) return;
            entity.ImagePath = relativePath;
            repo.Update(entity);
            await repo.SaveChangesAsync();
        }
    }
}
