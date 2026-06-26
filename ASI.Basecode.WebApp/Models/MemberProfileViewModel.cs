using ASI.Basecode.Services.ServiceModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberProfileViewModel
    {
        public UserViewModel User { get; set; }
        public List<FineViewModel> Fines { get; set; } = new();
        public int ActiveLoanCount { get; set; }
        public string FullName => $"{User?.FirstName} {User?.LastName}".Trim();
        public decimal TotalUnpaidFines => Fines?
            .FindAll(f => f.Status == ASI.Basecode.Resources.Constants.Enums.FineStatus.Unpaid)
            .Sum(f => f.Amount) ?? 0;
    }
}