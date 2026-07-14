using System;

namespace ASI.Basecode.Services.ServiceModels
{    
    public class MarkLostResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserFullName { get; set; }
        public string BookTitle { get; set; }
        public decimal? ReplacementPrice { get; set; }
        public string CurrencySymbol { get; set; }
    }

}