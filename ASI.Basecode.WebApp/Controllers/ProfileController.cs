using Microsoft.AspNetCore.Mvc;
using ASI.Basecode.Services.Interfaces; // Required to use IMemberService
using System.Security.Claims; // Required to get the logged-in user's ID

namespace ASI.Basecode.WebApp.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IMemberService _memberService;

        // Constructor Injection: This links the service to the controller
        public ProfileController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            // 1. Get the current user's ID (this assumes you are using ASP.NET Identity)
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Fetch the data using the service
            var model = _memberService.GetMemberProfile(userId);

            // 3. Pass the model to the View
            return View(model);
        }
    }
}