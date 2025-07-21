namespace FypDotNet.Models.Entities
{
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public IList<User> Users { get; } = new List<User>();

    }
}
