namespace FypDotNet.Models.Entities
{
    public class RegisterUser
    {
        public string name { get; set; }
        public string mail { get; set; }
        public string password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
