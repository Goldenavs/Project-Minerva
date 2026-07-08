namespace ASI.Basecode.WebApp.Models
{
    public class ForgotPasswordViewModel
    {
        public string Email { get; set; }
        public bool EmailSent { get; set; } // Triggers success state UI
        public int? CooldownSecondsRemaining { get; set; } // Non-null when rate-limited
    }
}