using DemoApplication.Model.DTOs;

namespace DemoApplication.BAL.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(string userId);
        Task<CartDto> AddItemAsync(string userId, AddCartItemDto dto);
        Task<bool> UpdateItemQuantityAsync(string userId, Guid cartItemId, int quantity);
        Task<bool> RemoveItemAsync(string userId, Guid cartItemId);
        Task<bool> ClearCartAsync(string userId);
    }
}
