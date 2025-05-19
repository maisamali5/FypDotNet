namespace FypDotNet.Models.Entities
{
    public class JwtSettings
    {
        public string key { get; set; }

        public string Issuer { get; set; }

        public string Audience { get; set; }

        public int ExpiryInMinutes { get; set; }
    }
}
