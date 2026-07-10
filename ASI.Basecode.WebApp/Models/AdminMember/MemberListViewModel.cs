using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Shared;     

namespace ASI.Basecode.WebApp.Models.AdminMember
{
    public class MemberListViewModel
    {
        public List<MemberSummaryItem> Members { get; set; }
        public string SearchQuery { get; set; }
        public string StatusFilter { get; set; }
        public PaginationMeta Pagination { get; set; }
        
        public int TotalMembers { get; set; }
        public int TotalSuspended { get; set; }
        public int TotalUnverified { get; set; }
    }
}
