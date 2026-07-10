using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace ASI.Basecode.WebApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IMemberService _memberService;

        public ProfileController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index(bool edit = false)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            var model = _memberService.GetMemberProfile(userId);
            if (model == null) return NotFound();

            model.IsEditMode = edit;

            // No extra steps needed here; Fines are already in the model!
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(MemberProfileViewModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                var invalidProfile = _memberService.GetMemberProfile(userId);
                invalidProfile.IsEditMode = true;
                invalidProfile.User = model.User;
                return View("Index", invalidProfile);
            }

            var result = _memberService.UpdateProfile(userId, model.User);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", result.Message);

            var profile = _memberService.GetMemberProfile(userId);
            profile.IsEditMode = true;

            return View("Index", profile);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(MemberProfileViewModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                var freshModel = _memberService.GetMemberProfile(userId);
                freshModel.IsEditMode = false;
                freshModel.ChangePasswordForm = model.ChangePasswordForm;
                return View("Index", freshModel);
            }

            var result = _memberService.UpdatePassword(userId, model.ChangePasswordForm);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Password changed successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Message);

            var errorModel = _memberService.GetMemberProfile(userId);
            errorModel.IsEditMode = false;
            return View("Index", errorModel);
        }
    }
}