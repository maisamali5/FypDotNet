using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class UserImages
    {
        public int UserImageId { get; set; }
        public string ImageUrl { get; set; } // Or path in local/remote storage
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // FK
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
