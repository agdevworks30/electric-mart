using DemoApplication.BAL.Interfaces;
using DemoApplication.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DemoApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // all cart operations require authentication
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            var cart = await _service.GetCartAsync(userId);
            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            var cart = await _service.AddItemAsync(userId, dto);
            return Ok(cart);
        }

        [HttpPut("items/{itemId:guid}")]
        public async Task<IActionResult> UpdateItem(Guid itemId, [FromBody] UpdateCartItemDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            var ok = await _service.UpdateItemQuantityAsync(userId, itemId, dto.Quantity);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("items/{itemId:guid}")]
        public async Task<IActionResult> RemoveItem(Guid itemId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            var ok = await _service.RemoveItemAsync(userId, itemId);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> Clear()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            var ok = await _service.ClearCartAsync(userId);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
