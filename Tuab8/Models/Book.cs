using System.ComponentModel.DataAnnotations;

namespace Asm8Api.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = "";

        [Required]
        [StringLength(150)]
        public string Author { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        [StringLength(300)]
        public string? Image { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
