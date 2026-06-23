namespace ASI.Basecode.WebApp.Models
{
    public class BookCardItem
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public string CoverImageURL { get; set; }
        public bool IsAvailable { get; set; }
        public int AvailableCopies { get; set; }
        public int TotalCopies { get; set; }
    }
}