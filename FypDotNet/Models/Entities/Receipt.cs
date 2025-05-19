using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Receipt
    {
        public int ReceiptId { get; set; } 
     
        public int Amount { get; set; }
        public DateTime ReceiptDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public int TransactionId { get; set; } // Foreign Key
        [JsonIgnore]
        public Transaction Transaction { get; set; }
    }
}

//public int UserID { get; set; } // Foreign Key
//public User User { get; set; }