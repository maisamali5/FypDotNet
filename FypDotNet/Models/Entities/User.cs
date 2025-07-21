using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }
    
        public  string Name { get; set; }
        public  string Mail { get; set; }
        public  string Password { get; set; }
        public  string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public  IList<PaymentMethod> PaymentMethods { get; } =new List<PaymentMethod>();
   
        public  IList<ShoppingSession> ShoppingSessions { get; }=new List<ShoppingSession>();
        //USER IMAGE 
        public IList<UserImages> UserImages { get; } = new List<UserImages>();

    }
}
