using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddInventory
    {
        public int Quantity { get; set; }

        public DateTime LastRestock { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //FK of Product 

        public int ProductId { get; set; }
        public AddProduct? Product { get; set; }
    }
}
