using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.WebApp.Models
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Please fill in all required fields")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Please fill in all required fields")]
        [MinLength(8, ErrorMessage = "Password does not meet requirements")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Please fill in all required fields")]
        [Compare("NewPassword", ErrorMessage = "New password do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}