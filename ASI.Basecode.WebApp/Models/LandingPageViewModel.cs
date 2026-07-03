using ASI.Basecode.Services.ServiceModels;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class LandingPageViewModel
    {
        public int TotalCatalogTitles { get; set; }
        public int TotalPhysicalCopies { get; set; }
        public int TotalActiveMembers { get; set; }
        public int TotalGenres { get; set; }

        public List<FeaturedBookViewModel> FeaturedBooks { get; set; }
            = new List<FeaturedBookViewModel>();
    }
}