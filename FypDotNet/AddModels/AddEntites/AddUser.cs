using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddUser
    {
      //  public string UserImage { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //public string ImageUrl { get; set; }
        //public string ImagePublicUrl { get; set; }
        public IList<PaymentMethod> PaymentMethods { get; } = new List<PaymentMethod>();
        public IList<ShoppingSession> ShoppingSessions { get; } = new List<ShoppingSession>();

        //USerIMAGEE
        public IList<UserImages> UserImages { get; } = new List<UserImages>();
    }
}
