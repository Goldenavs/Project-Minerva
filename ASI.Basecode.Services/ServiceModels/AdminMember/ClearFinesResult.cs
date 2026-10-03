using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class ClearFinesResult
    {
        public bool Success { get; set; }
        public Guid UserId { get; set; }
        public string UserFullName { get; set; }
    }
}