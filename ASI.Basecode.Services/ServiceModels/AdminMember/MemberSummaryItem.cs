using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class MemberSummaryItem
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int ActiveLoansCount { get; set; }
        public decimal TotalUnpaidFines { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
