using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddPaymentMethod
    {
        public int CardNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int CVV { get; set; }
        public string BillingAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //using FK of User
        public int UserId { get; set; } //FK
        public AddUser? User { get; set; }

        //public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        //public Transaction? Transaction { get; }
    }
}
