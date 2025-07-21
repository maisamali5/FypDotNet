using FypDotNet.Models.Entities;

namespace FypDotNet.AddModels.AddEntites
{
    public class AddUserImage
    {
        public string ImageUrl { get; set; } // Or path in local/remote storage
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public AddUser? User { get; set; }
    }
}
