using System;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Services.ServiceModels
{
    public class LoanViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid BookCopyId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string AccessionNumber { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int RenewalCount { get; set; }
        public Enums.LoanStatus Status { get; set; }
        public Enums.ReminderStatus ReminderStatus { get; set; }
    }
}
