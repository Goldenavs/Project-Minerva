using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ASI.Basecode.WebApp.Controllers
{
    [Authorize]
    public class ProfileController : ControllerBase<ProfileController>
    {
        private readonly IUserService _userService;

        public ProfileController(
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IMapper mapper,
                            IUserService userService) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            this._userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var user = _userService.GetUserById(Guid.Parse(UserId));
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new MemberProfileViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                MemberSince = user.CreatedAt,
                IsActive = user.IsActive,
                ActiveLoansCount = 0,     // TODO: wire up once Loan repository/service exists
                UnpaidFinesTotal = 0,     // TODO: wire up once Fine repository/service exists
                Fines = new List<FineViewModel>() // TODO: same as above
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult EditProfile(MemberProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields";
                return RedirectToAction("Index");
            }

            try
            {
                var success = _userService.UpdateUserInfo(Guid.Parse(UserId), model.Email, model.PhoneNumber, model.Address);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Contact information updated successfully." : "Please fill in all required fields";
            }
            catch (InvalidDataException)
            {
                TempData["ErrorMessage"] = "Email address already registered";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                TempData["ErrorMessage"] = firstError ?? "Please fill in all required fields";
                return RedirectToAction("Index");
            }

            var success = _userService.ChangePassword(Guid.Parse(UserId), model.CurrentPassword, model.NewPassword);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Password successfully updated" : "Current password is incorrect";

            return RedirectToAction("Index");
        }
    }
}