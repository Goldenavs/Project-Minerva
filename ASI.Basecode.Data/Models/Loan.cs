using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Data.Models
{
    public class Loan
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User Student { get; set; } = null!;

        public Guid BookCopyId { get; set; }
        [ForeignKey(nameof(BookCopyId))]
        public BookCopy PhysicalBook { get; set; } = null!;

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        
        public int RenewalCount { get; set; }
        
        public Enums.LoanStatus Status { get; set; }
        public Enums.ReminderStatus ReminderStatus { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation Property
        public List<Fine> Fines { get; set; } = new();
    }
}