using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BorrowBookResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}
