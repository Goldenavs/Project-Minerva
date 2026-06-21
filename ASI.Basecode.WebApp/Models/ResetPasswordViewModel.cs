using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.WebApp.Models
{
    public class ResetPasswordViewModel
    {
        public string Token { get; set; } // From email link
        public string Email { get; set; }
        
        [Required(ErrorMessage = "New Password is required.")]
        public string NewPassword { get; set; }
        
        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("NewPassword", ErrorMessage = "Password and Confirmation Password must match.")]
        public string ConfirmPassword { get; set; }
    }
}
