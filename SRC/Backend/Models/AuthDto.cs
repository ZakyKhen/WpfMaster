namespace WpfMaster.Api.Models
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; } = 3; // Default to Student
        public int? ClassId { get; set; }
        public string? ClassCode { get; set; }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public User? User { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class ExternalCallbackRequest
    {
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Provider { get; set; }
        public string? ProviderId { get; set; }
        public string? AccessToken { get; set; }
    }
}
