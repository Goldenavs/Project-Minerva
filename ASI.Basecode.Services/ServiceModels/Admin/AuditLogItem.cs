using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class AuditLogItem
    {
        public long Id { get; set; }
        public string AdminName { get; set; }    
        public string Action { get; set; }       
        public string Description { get; set; }   
        public DateTime Timestamp { get; set; }
    }
}
