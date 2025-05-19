using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //FK of  category
        public int CategoryId { get; set; }
        [JsonIgnore]
        public Category Category { get; set; }

        public  IList <Inventory> Inventories { get; } = new List<Inventory>();
        public IList <Cartitem> Cartitems { get; } = new List<Cartitem>();
        public IList <SessionEvent> SessionEvents { get; } = new List<SessionEvent>();

    }
}
