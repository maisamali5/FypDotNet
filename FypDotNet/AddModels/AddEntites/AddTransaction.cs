using FypDotNet.Models.Entities;
using System.Text.Json.Serialization;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddTransaction
    {
        public int Amount { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentTime { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


      
        public int SessionId { get; set; }
     
        public AddShoppingSession? ShoppingSession { get; set; }
        public int PaymentMethodId { get; set; }

        public AddPaymentMethod? PaymentMethod { get; set; }
        public IList<Receipt> Receipts { get; } = new List<Receipt>();
    }
}
//FK
//public int user_id { get; set; } //FK
//public User? User { get; set; }
//public int Session_id { get; set; }
//public virtual ShoppingSession ShoppingSession { get; set; }