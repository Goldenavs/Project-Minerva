using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BookCsvRecord
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Edition { get; set; }
        public string Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string Description { get; set; }
        public decimal ReplacementPrice { get; set; }
        public string GenreName { get; set; }
        public string CoverImageURL { get; set; }
        public int InitialCopyCount { get; set; } = 1;
    }
}
