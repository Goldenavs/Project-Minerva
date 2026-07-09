using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.WebApp.Models.AdminMember
{
    public class MemberDetailViewModel
    {
        public UserViewModel MemberInfo { get; set; }
        public List<LoanViewModel> ActiveLoans { get; set; }
        public List<LoanViewModel> LoanHistory { get; set; }
        public List<FineViewModel> Fines { get; set; }
        public decimal TotalUnpaidFines { get; set; }
        public Shared.PaginationMeta LoanPagination { get; set; }
        public Shared.PaginationMeta FinePagination { get; set; }
    }
}
