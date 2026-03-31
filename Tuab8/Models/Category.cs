using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Asm8Api.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [JsonIgnore]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
