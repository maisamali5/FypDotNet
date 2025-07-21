using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class SessionEvent
    {
        public  int EventId { get; set; }
        public  string EventType { get; set; }
        public DateTime EventTime { get; set; }

        //fk

        public int SessionId { get; set; }
        [JsonIgnore]
        public ShoppingSession ShoppingSession { get; set; }

        public int ProductId { get; set; }
        [JsonIgnore]
        public Product Product { get; set; }

    }
}
