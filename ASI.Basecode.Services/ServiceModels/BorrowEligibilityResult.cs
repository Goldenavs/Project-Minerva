using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BorrowEligibilityResult
    {
        public int LoansAvailable { get; set; }
        public string RestrictionReason { get; set; }
        public bool CanBorrow => LoansAvailable > 0 && string.IsNullOrEmpty(RestrictionReason);
    }
}