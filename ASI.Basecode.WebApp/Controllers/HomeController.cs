using System;
using System.Linq;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ASI.Basecode.WebApp.Controllers
{
    /// <summary>
    /// Home Controller
    /// </summary>
    public class HomeController : ControllerBase<HomeController>
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;
        private readonly IGenreService _genreService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        /// <param name="mapper"></param>
        /// <param name="bookService"></param>
        /// <param name="userService"></param>
        /// <param name="genreService"></param>
        public HomeController(IHttpContextAccessor httpContextAccessor,
                              ILoggerFactory loggerFactory,
                              IConfiguration configuration,
                              IBookService bookService,
                              IUserService userService,
                              IGenreService genreService,
                              IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _bookService = bookService;
            _userService = userService;
            _genreService = genreService;
        }

        /// <summary>
        /// Returns Home View with live landing page statistics.
        /// </summary>
        /// <returns> Home View </returns>
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
                if (role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else if (role == "Member")
                {
                    return RedirectToAction("Index", "Catalog");
                }
            }

            var (_, _, totalMembers) = _userService.GetMembers(null, "Active", 1, int.MaxValue);

            var viewModel = new LandingPageViewModel
            {
                TotalCatalogTitles = _bookService.GetTotalUniqueTitles(),
                TotalPhysicalCopies = _bookService.GetTotalPhysicalCopies(),
                TotalActiveMembers = totalMembers,
                TotalGenres = _genreService.GetGenres().Count,
                // Assign the featured books here (assuming GetFeaturedBooks returns List<BookViewModel>)
                FeaturedBooks = _bookService.GetFeaturedBooks(3)
            };

            Console.WriteLine("DEBUG: FeaturedBooks Count = " + (viewModel.FeaturedBooks?.Count ?? 0));

            return View(viewModel);
        }

        /// <summary>
        /// Handles HTTP Error Status Codes
        /// </summary>
        [AllowAnonymous]
        public IActionResult Error(int statusCode)
        {
            if (statusCode == 404)
            {
                // If it's a 404, return the specific NotFound view
                return View("NotFound");
            }

            return View("Error"); //other errors
        }

    }
}