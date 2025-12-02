using System.ComponentModel.DataAnnotations;

namespace DemoApplication.DAL.Entities
{
    public class Cart
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
