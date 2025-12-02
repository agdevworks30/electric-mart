using AutoMapper;
using DemoApplication.BAL.Interfaces;
using DemoApplication.DAL.Entities;
using DemoApplication.DAL.Repository;
using DemoApplication.Model.DTOs;

namespace DemoApplication.BAL.Services
{
    public class CartService : ICartService
    {
        private readonly IGenericRepository<Cart> _cartRepo;
        private readonly IGenericRepository<CartItem> _itemRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IMapper _mapper;

        public CartService(IGenericRepository<Cart> cartRepo,
                           IGenericRepository<CartItem> itemRepo,
                           IGenericRepository<Product> productRepo,
                           IMapper mapper)
        {
            _cartRepo = cartRepo;
            _itemRepo = itemRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<CartDto> GetCartAsync(string userId)
        {
            var cart = (await _cartRepo.FindAsync(c => c.UserId == userId)).FirstOrDefault();
            if (cart == null)
            {
                cart = new Cart { Id = Guid.NewGuid(), UserId = userId };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            var items = await _itemRepo.FindAsync(i => i.CartId == cart.Id);
            // populate product info manually
            var itemDtos = new List<CartItemDto>();
            foreach (var item in items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null) continue;
                var dto = new CartItemDto
                {
                    Id = item.Id,
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductPrice = product.Price,
                    ProductImagePath = product.ImagePath,
                    Quantity = item.Quantity
                };
                itemDtos.Add(dto);
            }
            return new CartDto { Id = cart.Id, UserId = userId, Items = itemDtos };
        }

        public async Task<CartDto> AddItemAsync(string userId, AddCartItemDto dto)
        {
            var cart = (await _cartRepo.FindAsync(c => c.UserId == userId)).FirstOrDefault();
            if (cart == null)
            {
                cart = new Cart { Id = Guid.NewGuid(), UserId = userId };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            if (product == null) throw new KeyNotFoundException("Product not found");

            var existingItems = await _itemRepo.FindAsync(i => i.CartId == cart.Id && i.ProductId == dto.ProductId);
            var existing = existingItems.FirstOrDefault();
            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
                _itemRepo.Update(existing);
            }
            else
            {
                var item = new CartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                await _itemRepo.AddAsync(item);
            }
            await _itemRepo.SaveChangesAsync();
            return await GetCartAsync(userId);
        }

        public async Task<bool> UpdateItemQuantityAsync(string userId, Guid cartItemId, int quantity)
        {
            if (quantity < 1) return false;
            var cart = (await _cartRepo.FindAsync(c => c.UserId == userId)).FirstOrDefault();
            if (cart == null) return false;
            var item = await _itemRepo.GetByIdAsync(cartItemId);
            if (item == null || item.CartId != cart.Id) return false;
            item.Quantity = quantity;
            _itemRepo.Update(item);
            await _itemRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveItemAsync(string userId, Guid cartItemId)
        {
            var cart = (await _cartRepo.FindAsync(c => c.UserId == userId)).FirstOrDefault();
            if (cart == null) return false;
            var item = await _itemRepo.GetByIdAsync(cartItemId);
            if (item == null || item.CartId != cart.Id) return false;
            _itemRepo.Delete(item);
            await _itemRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearCartAsync(string userId)
        {
            var cart = (await _cartRepo.FindAsync(c => c.UserId == userId)).FirstOrDefault();
            if (cart == null) return false;
            var items = await _itemRepo.FindAsync(i => i.CartId == cart.Id);
            foreach (var item in items)
            {
                _itemRepo.Delete(item);
            }
            await _itemRepo.SaveChangesAsync();
            return true;
        }
    }
}
