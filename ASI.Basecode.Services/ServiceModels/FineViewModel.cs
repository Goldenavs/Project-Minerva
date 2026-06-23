using System;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Services.ServiceModels
{
    public class FineViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid LoanId { get; set; }
        public string BookTitle { get; set; }
        public decimal Amount { get; set; }
        public Enums.FineType FineType { get; set; }
        public Enums.FineStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}
