using FypDotNet.Models.Entities;
using Pgvector;
using System.ComponentModel.DataAnnotations.Schema;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddUser
    {
      //  public string UserImage { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        //[Column(TypeName = "vector(128)")]
        public String FaceEmbedding { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public IList<PaymentMethod> PaymentMethods { get; } = new List<PaymentMethod>();
        public IList<ShoppingSession> ShoppingSessions { get; } = new List<ShoppingSession>();

        //USerIMAGEE
        public IList<UserImages> UserImages { get; } = new List<UserImages>();
    }
}
