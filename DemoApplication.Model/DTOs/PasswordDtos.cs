namespace DemoApplication.Model.DTOs
{
    public class ForgotPasswordDto
    {
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordDto
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty; // raw token from email (will be URL decoded by caller if needed)
        public string NewPassword { get; set; } = string.Empty;
    }
}
