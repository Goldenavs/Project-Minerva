namespace ASI.Basecode.WebApp.Models
{
    using System.ComponentModel.DataAnnotations;

    public class ResendVerificationViewModel
    {
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; }
        public bool EmailSent { get; set; }
    }
}
