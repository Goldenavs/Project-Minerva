using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class SystemSettingsViewModel
    {
        public int Id { get; set; }
        public decimal BaseFineAmount { get; set; }
        public decimal DailyOverdueRate { get; set; }
        public int MaxLoanLimit { get; set; }
        public int StandardLoanDays { get; set; }
        public int MaxRenewals { get; set; }
    }
}
