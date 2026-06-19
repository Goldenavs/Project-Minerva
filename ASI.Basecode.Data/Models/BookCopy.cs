using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Data.Models
{
    [Index(nameof(AccessionNumber), IsUnique = true)]
    public class BookCopy
    {
        [Key]
        public Guid Id { get; set; }

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = null!;

        [Required]
        public string AccessionNumber { get; set; } = null!;
        
        public Enums.BookStatus Status { get; set; }

        #nullable enable
        public string? ConditionRemarks { get; set; }
        #nullable disable

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation Property
        public List<Loan> LoanHistory { get; set; } = new();
    }
}