using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class MarkReturnedResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public bool WasOverdue { get; set; }
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserFullName { get; set; }
        public string BookTitle { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public string CurrencySymbol { get; set; }
    }
}
