using FypDotNet.AddModels.AddEntites;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class ShoppingSession
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionId {  get; set; }
        public DateTime StartTime { get; set; }
        public  DateTime EndTime { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //using FK of User
        public int UserId { get; set; } //FK 
        [JsonIgnore]
        public User User { get; set; }

        //relationship
   
        public IList<Cartitem> Cartitems { get; } = new List<Cartitem>();
        public IList<SessionEvent> SessionEvents { get; } = new List<SessionEvent>();
     
        public  Transaction? Transaction { get; }
        
    }
}
