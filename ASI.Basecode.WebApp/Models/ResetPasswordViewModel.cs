namespace ASI.Basecode.WebApp.Models
{
    public class ResetPasswordViewModel
    {
        public string Token { get; set; } // From email link
        public string Email { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
