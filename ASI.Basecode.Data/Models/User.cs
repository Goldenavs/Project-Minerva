using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Data.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        [Key]
        public Guid Id { get; set; }
    
        #nullable enable
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        
        public Enums.UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public int FailedLoginCount { get; set; }
        
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailTokenExpiry { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordTokenExpiry { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        // Navigation Properties
        public List<Loan> LoanHistory { get; set; } = new();
        public List<Fine> Fines { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public List<AdminLog> AdminLogs { get; set; } = new();
    }
}