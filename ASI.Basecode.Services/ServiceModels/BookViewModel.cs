using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public int GenreId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Edition { get; set; }
        public string Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string Description { get; set; }
        public string CoverImageURL { get; set; }
        public decimal ReplacementPrice { get; set; }
    }
}
