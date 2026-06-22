using ASI.Basecode.Data.Models;
using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class AdminBookDetailViewModel
    {
        public Book Book { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }
}
