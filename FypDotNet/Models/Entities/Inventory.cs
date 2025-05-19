using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }

        public DateTime LastRestock { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //FK of Product 

        public int ProductId { get; set; }
        [JsonIgnore]
        public  Product Product { get; set; }
    }
}
