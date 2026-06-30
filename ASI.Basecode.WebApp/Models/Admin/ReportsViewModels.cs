using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class ReportsHubViewModel
    {
        public ReportRequestModel BorrowingRequest { get; set; }
        public ReportRequestModel MemberRequest { get; set; }
    }

    public class ReportRequestModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
