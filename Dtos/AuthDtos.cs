namespace El_3ear.Dtos
{
    public class LoginDto
    {
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;

        public DateTime Expiration { get; set; }

        public string Email { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public IList<string> Roles { get; set; } = new List<string>();
    }
   
    public class RegisterDto
    {
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string? University { get; set; }

        public string? Faculty { get; set; }

        public string Password { get; set; } = null!;

        public string ConfirmPassword { get; set; } = null!;
    }

    public class UserDto
    {
        public string Id { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? University { get; set; }
        public string? Faculty { get; set; }
    }
}