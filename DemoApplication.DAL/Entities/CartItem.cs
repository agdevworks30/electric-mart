using System.ComponentModel.DataAnnotations;

namespace DemoApplication.DAL.Entities
{
    public class CartItem
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = null!;
        [Required]
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
