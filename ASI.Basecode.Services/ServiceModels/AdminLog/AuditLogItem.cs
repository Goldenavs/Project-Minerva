using System;

namespace ASI.Basecode.Services.ServiceModels
{
    /// <summary>
    /// Display-ready row model for the audit trail table.
    /// AdminName and Description are resolved/computed at the service layer.
    /// Used as the model for the _AuditLogRow.cshtml partial.
    /// </summary>
    public class AuditLogItem
    {
        public long Id { get; set; }
        public string AdminName { get; set; }     // Resolved via JOIN on User
        public string Action { get; set; }        // Enum name as display string
        public string Description { get; set; }   // Computed from Action + TargetEntity + TargetID
        public DateTime Timestamp { get; set; }
    }
}
