using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Data.Models
{
    public class Fine
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User Student { get; set; } = null!;

        public Guid LoanId { get; set; }
        [ForeignKey(nameof(LoanId))]
        public Loan Loan { get; set; } = null!;

        public decimal Amount { get; set; }
        
        public Enums.FineType FineType { get; set; }
        public Enums.FineStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}