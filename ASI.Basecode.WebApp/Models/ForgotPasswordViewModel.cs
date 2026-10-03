namespace ASI.Basecode.WebApp.Models
{
    using System.ComponentModel.DataAnnotations;

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; }
        public bool EmailSent { get; set; } // Triggers success state UI
        public int? CooldownSecondsRemaining { get; set; } // Non-null when rate-limited
    }
}