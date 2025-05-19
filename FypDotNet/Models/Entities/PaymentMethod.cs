using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class PaymentMethod
    {
      
        public int PaymentMethodId {  get; set; }
        
        public int CardNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int CVV { get; set; }
        public string BillingAddress {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //using FK of User

        public int UserId { get; set; } //FK
        [JsonIgnore]
        public User User { get; set; }

        //public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        //public Transaction Transaction { get; }
        //public int TransactionId { get; set; }
      // public virtual ICollection<Transaction> Transactions { get; } = new List<Transaction>();
    }
}
