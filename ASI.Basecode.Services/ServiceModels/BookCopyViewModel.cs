using System;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BookCopyViewModel
    {
        public Guid Id { get; set; }
        public int BookId { get; set; }
        public string AccessionNumber { get; set; }
        public Enums.BookStatus Status { get; set; }
        public string ConditionRemarks { get; set; }
    }
}
