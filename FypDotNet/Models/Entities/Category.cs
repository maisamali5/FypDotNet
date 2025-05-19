using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Category
    {
       //[Column("category_id")]
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public IList<Product> Products { get; } = new List<Product>();
    }
}
