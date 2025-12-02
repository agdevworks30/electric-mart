using System.ComponentModel.DataAnnotations;

namespace DemoApplication.DAL.Entities
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? Description { get; set; }
        // one-to-many relationship
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
