using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class Cartitem
    {
        public int CartItemId { get; set; }
        public  int Quantity { get; set; }
        public int SubTotal { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

         
        //[Required]
        public int SessionId { get; set; }
        [JsonIgnore]
        public ShoppingSession ShoppingSession { get; set; } //FK


        public int ProductId { get; set; } //FK
        [JsonIgnore]
        public  Product Product { get; set; }
    }
}
