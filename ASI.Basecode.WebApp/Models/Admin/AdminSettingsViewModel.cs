
using System;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class AdminSettingsViewModel
    {
        public SystemSettingsViewModel SystemSettings { get; set; }
        public List<GenreViewModel> Genres { get; set; }
        public Shared.PaginationMeta Pagination { get; set; }
    }
}