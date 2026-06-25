using System;
using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.Data.Models
{
    public class SystemSettings
    {
        [Key]
        public int Id { get; set; }

        public decimal BaseFineAmount { get; set; }
        public decimal DailyOverdueRate { get; set; }
        public int MaxLoanLimit { get; set; }
        public int StandardLoanDays { get; set;}
        public int MaxRenewals { get; set; }
        
        public DateTime UpdatedAt { get; set; }
    }
}