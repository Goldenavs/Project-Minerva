using System;
using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.Services.ServiceModels
{
    public class EditBookViewModel
    {
        public int BookId { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        [Required]
        public string Author { get; set; }
        
        public string ISBN { get; set; }
        
        public string Edition { get; set; }
        
        [Required]
        public int GenreId { get; set; }
        
        public int? PublicationYear { get; set; }
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }
        
        public string Description { get; set; }
        
        public string Publisher { get; set; }
        
        public string CoverImageURL { get; set; }
        
        public int InitialCopyCount { get; set; }
    }
}
