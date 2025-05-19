using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public  int Amount { get; set; }
        public  string PaymentStatus { get; set; }
        public DateTime PaymentTime { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    
        public  int SessionId { get; set; }
        [JsonIgnore]
        public  ShoppingSession ShoppingSession { get; set; }

        public  int PaymentMethodId { get; set; }
        [JsonIgnore]
        public  PaymentMethod PaymentMethod { get; set; }

        public  IList<Receipt> Receipts { get; } = new List<Receipt>();

    }
}

//FK
//public int user_id { get; set; } //FK
//public User? User { get; set; }
//public int Session_id { get; set; }
//public virtual ShoppingSession ShoppingSession { get; set; }