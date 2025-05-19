using FypDotNet.Models.Entities;
using System.Text.Json.Serialization;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddShoppingSession
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //using FK of User
        public int UserId { get; set; } //FK 
        public AddUser? User { get; set; }


        //relationship
        public AddCartitem? Cartitem { get; }
        // public virtual Transaction Transaction { get; set; }\

        public AddTransaction? Transaction { get; }
        public IList<SessionEvent> SessionEvents { get; } = new List<SessionEvent>();
    }
}
