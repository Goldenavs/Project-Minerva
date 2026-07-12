using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ASI.Basecode.Services.ServiceModels
{
    public class MemberProfileViewModel
    {
        public UserViewModel User { get; set; }
        public List<FineViewModel> Fines { get; set; } = new();
        public int ActiveLoanCount { get; set; }
        public bool IsEditMode { get; set; }
        public ChangePasswordModel ChangePasswordForm { get; set; } = new();

        public string FullName => $"{User?.FirstName} {User?.LastName}".Trim();
        public decimal TotalUnpaidFines => Fines?
            .FindAll(f => f.Status == ASI.Basecode.Resources.Constants.Enums.FineStatus.Unpaid)
            .Sum(f => f.Amount) ?? 0;
    }

    public class ChangePasswordModel
    {
        [Required(ErrorMessage = "Current password is required.")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "New password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d\s]).{8,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Please confirm your new password.")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }
}