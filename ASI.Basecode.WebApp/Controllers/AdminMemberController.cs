using Microsoft.AspNetCore.Mvc;
using System;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminMemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(Guid id)
        {
            return View();
        }
    }
}
