using System;

namespace ASI.Basecode.Services.ServiceModels
{
    /// <summary>
    /// Flat DTO that maps closely to the AdminLog entity.
    /// Used for service-layer operations and data transfer.
    /// </summary>
    public class AdminLogViewModel
    {
        public long Id { get; set; }
        public Guid AdminId { get; set; }
        public string Action { get; set; }
        public string TargetEntity { get; set; }
        public string TargetID { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
