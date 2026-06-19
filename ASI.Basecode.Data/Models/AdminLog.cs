using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASI.Basecode.Data.Models
{
    public class AdminLog
    {
        [Key]
        public long Id { get; set; } // BigInt for high-volume logs

        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User AdminUser { get; set; } = null!;

        public string Action { get; set; } = null!;
        public string TargetEntity { get; set; } = null!;
        public string TargetID { get; set; } = null!;
        
        public DateTime Timestamp { get; set; }
    }
}