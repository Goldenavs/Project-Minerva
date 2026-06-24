using System;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Shared;

namespace ASI.Basecode.WebApp.Models.Admin
{
    /// <summary>
    /// Composite view model for the Admin/AuditTrail view.
    /// Strongly typed to the AuditTrail.cshtml Razor view.
    /// </summary>
    public class AuditTrailViewModel
    {
        public List<AuditLogItem> Logs { get; set; }
        public string SearchQuery { get; set; }
        public string ActionFilter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public PaginationMeta Pagination { get; set; }
    }
}
