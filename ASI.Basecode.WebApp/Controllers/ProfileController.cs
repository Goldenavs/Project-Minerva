using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using ASI.Basecode.Services.Helpers;
using System.Threading.Tasks;
using System;

namespace ASI.Basecode.WebApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        public ProfileController(IMemberService memberService, IUserService userService, IEmailService emailService)
        {
            _memberService = memberService;
            _userService = userService;
            _emailService = emailService;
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

            ModelState.Remove("ChangePasswordForm.CurrentPassword");
            ModelState.Remove("ChangePasswordForm.NewPassword");
            ModelState.Remove("ChangePasswordForm.ConfirmPassword");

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
        public async Task<IActionResult> ChangePassword(MemberProfileViewModel model)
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
                var userForEmail = _userService.GetUserById(Guid.Parse(userId));
                if (userForEmail != null)
                {
                    var loginLink = Url.Action("Login", "Account", null, Request.Scheme);
                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Password Changed Successfully",
                        "Your password has been changed successfully. If you did not make this change, please contact support immediately.",
                        loginLink,
                        "Log In"
                    );
                    await _emailService.SendEmailAsync(userForEmail.Email, "Password Changed Successfully - Project Minerva", emailBody);
                }

                TempData["SuccessMessage"] = "Password changed successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("ChangePasswordForm.CurrentPassword", "Incorrect current password.");

            var errorModel = _memberService.GetMemberProfile(userId);
            errorModel.IsEditMode = false;
            return View("Index", errorModel);
        }
    }
}