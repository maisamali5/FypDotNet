using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddSessionEvent
    {
        public string EventType { get; set; }
        public DateTime EventTime { get; set; }

        //fk

        public int SessionId { get; set; }
        public AddShoppingSession? ShoppingSession { get; set; }

        public int ProductId { get; set; }
        public AddProduct? Product { get; set; }

    }
}
