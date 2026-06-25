using ASI.Basecode.Services.ServiceModels;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberLoansViewModel
    {
        public List<LoanViewModel> CurrentLoans { get; set; } = new();
        public List<LoanViewModel> LoanHistory { get; set; } = new();
    }
}