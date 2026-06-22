using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberProfileViewModel
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";

        [Required(ErrorMessage = "Please fill in all required fields")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public DateTime MemberSince { get; set; }
        public bool IsActive { get; set; }

        public int ActiveLoansCount { get; set; }
        public decimal UnpaidFinesTotal { get; set; }
        public List<FineViewModel> Fines { get; set; } = new();
    }
}