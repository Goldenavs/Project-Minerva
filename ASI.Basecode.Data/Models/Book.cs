using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASI.Basecode.Data.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        public int GenreId { get; set; }
        [ForeignKey(nameof(GenreId))]
        public Genre Genre { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;

        #nullable enable
        public string? ISBN { get; set; }
        public string? Edition { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? Description { get; set; }
        public string? CoverImageURL { get; set; }
        #nullable disable
        public decimal ReplacementPrice { get; set; }
        #nullable enable

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation Properties
        public List<BookCopy> Copies { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}