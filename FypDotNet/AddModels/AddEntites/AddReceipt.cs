

using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddReceipt
    {
        public int Amount { get; set; }
        public DateTime ReceiptDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


        public int TransactionId { get; set; } // Foreign Key
    
        //public AddTransaction? Transaction { get; set; }

    }
}
