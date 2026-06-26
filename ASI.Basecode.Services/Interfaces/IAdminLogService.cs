using System;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IAdminLogService
    {
        void LogAction(Guid adminId, AdminAction action, string targetEntity, string targetId);
        (List<AuditLogItem> Data, int TotalCount, int TotalPages) GetAuditLogs(string searchQuery, string actionFilter, DateTime? startDate, DateTime? endDate, int page, int pageSize);
        byte[] ExportAuditLogsCsv(DateTime? startDate, DateTime? endDate);

        // --- DASHBOARD ---
        List<RecentActivityItem> GetRecentActivity(int count = 5);
    }
}
