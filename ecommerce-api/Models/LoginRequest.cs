namespace ecommerce_api.Models
{
    public class LoginRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string GoogleId { get; set; } = "";
        public string Picture { get; set; } = "";
    }
}
