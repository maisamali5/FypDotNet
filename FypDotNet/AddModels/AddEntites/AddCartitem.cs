using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddCartitem
    {
        public int Quantity { get; set; }
        public int SubTotal { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        //FK 
        public int SessionId { get; set; }
        public  AddShoppingSession? ShoppingSession { get; set; }

        public int ProductId { get; set; }
        public AddProduct? Product { get; set; }
    }
}
