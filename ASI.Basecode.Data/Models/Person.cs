using System;
using System.Collections.Generic;

namespace ASI.Basecode.Data.Models
{
    public partial class Person
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
