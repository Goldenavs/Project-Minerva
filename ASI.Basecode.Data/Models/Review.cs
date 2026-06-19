using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASI.Basecode.Data.Models
{
    public class Review
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User Student { get; set; } = null!;

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book CatalogBook { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }
        
        #nullable enable
        public string? Comment { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }
}