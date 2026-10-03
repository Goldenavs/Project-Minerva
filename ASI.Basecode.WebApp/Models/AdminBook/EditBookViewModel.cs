using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASI.Basecode.WebApp.Models.AdminBook
{
    public class EditBookViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(100, ErrorMessage = "Author cannot exceed 100 characters.")]
        public string Author { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters.")]
        public string ISBN { get; set; }

        [StringLength(50, ErrorMessage = "Edition cannot exceed 50 characters.")]
        public string Edition { get; set; }

        [Required(ErrorMessage = "Publisher is required.")]
        [StringLength(100, ErrorMessage = "Publisher cannot exceed 100 characters.")]
        public string Publisher { get; set; }

        [Required(ErrorMessage = "Publication Year is required.")]
        [Display(Name = "Publication Year")]
        [Range(1000, 9999, ErrorMessage = "Please enter a valid year.")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        [Url(ErrorMessage = "Please enter a valid URL (e.g., https://example.com/cover.jpg).")]
        public string CoverImageURL { get; set; }

        public Microsoft.AspNetCore.Http.IFormFile CoverImageFile { get; set; }

        [Required(ErrorMessage = "Initial copy count is required.")]
        [Display(Name = "Initial Copy Count")]
        public int InitialCopyCount { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }

        public List<SelectListItem> GenreOptions { get; set; }
    }
}
