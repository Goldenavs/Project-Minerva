using System;
using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class GenreFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Genre name is required.")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }
    }
}