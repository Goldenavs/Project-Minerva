using System;
using CsvHelper.Configuration.Attributes;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BookCsvRecord
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        
        [Optional]
        public string Edition { get; set; }
        
        public string Publisher { get; set; }
        public int? PublicationYear { get; set; }
        
        [Optional]
        public string Description { get; set; }
        
        public decimal ReplacementPrice { get; set; }
        public string GenreName { get; set; }
        
        [Optional]
        public string CoverImageURL { get; set; }
        
        public int InitialCopyCount { get; set; } = 1;
    }
}
