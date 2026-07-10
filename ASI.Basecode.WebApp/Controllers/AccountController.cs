using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Helpers;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Manager;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Authentication;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Models.Account;
using ASI.Basecode.WebApp.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AccountController : ControllerBase<AccountController>
    {
        private readonly SessionManager _sessionManager;
        private readonly SignInManager _signInManager;
        private readonly TokenValidationParametersFactory _tokenValidationParametersFactory;
        private readonly TokenProviderOptionsFactory _tokenProviderOptionsFactory;
        private readonly IConfiguration _appConfiguration;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="signInManager">The sign in manager.</param>
        /// <param name="localizer">The localizer.</param>
        /// <param name="userService">The user service.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="tokenValidationParametersFactory">The token validation parameters factory.</param>
        /// <param name="tokenProviderOptionsFactory">The token provider options factory.</param>
        /// <param name="emailService">The email service.</param>
        public AccountController(
                            SignInManager signInManager,
                            IHttpContextAccessor httpContextAccessor,
                            ILoggerFactory loggerFactory,
                            IConfiguration configuration,
                            IMapper mapper,
                            IUserService userService,
                            TokenValidationParametersFactory tokenValidationParametersFactory,
                            TokenProviderOptionsFactory tokenProviderOptionsFactory,
                            IEmailService emailService) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            this._sessionManager = new SessionManager(this._session);
            this._signInManager = signInManager;
            this._tokenProviderOptionsFactory = tokenProviderOptionsFactory;
            this._tokenValidationParametersFactory = tokenValidationParametersFactory;
            this._appConfiguration = configuration;
            this._userService = userService;
            this._emailService = emailService;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login()
        {
            TempData["returnUrl"] = System.Net.WebUtility.UrlDecode(HttpContext.Request.Query["ReturnUrl"]);
            this._sessionManager.Clear();
            this._session.SetString("SessionId", System.Guid.NewGuid().ToString());
            return this.View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl)
        {
            this._session.SetString("HasSession", "Exist");

            User user = new User();
            var loginResult = _userService.AuthenticateUser(model.Email, model.Password, ref user, out int remainingAttempts);

            if (loginResult == LoginResult.Success)
            {
                await this._signInManager.SignInAsync(user, true); // Always persistent
                this._session.SetString("UserName", $"{user.FirstName} {user.LastName}");
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                
                return RedirectToAction("Index", "Home");
            }
            else if (loginResult == LoginResult.EmailNotVerified)
            {
                TempData["ErrorMessage"] = "Please verify your email address. If you need a new link, click 'Resend Verification Email' below.";
                return View(model);
            }
            else if (loginResult == LoginResult.LockedOut)
            {
                TempData["ErrorMessage"] = "Your account has been locked due to too many failed attempts. Please use Forgot Password to reset it.";
                return View(model);
            }
            else
            {
                TempData["ErrorMessage"] = remainingAttempts > 0
     ? $"Incorrect Email or Password. {remainingAttempts} attempt{(remainingAttempts == 1 ? "" : "s")} remaining before your account is locked."
     : "Incorrect Email or Password.";
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            try
            {
                var user = new User();
                _mapper.Map(model, user);
                var token = _userService.AddUser(user, model.Password);
                
                var verifyLink = Url.Action("VerifyEmail", "Account", new { email = model.Email, token = token }, Request.Scheme);
                var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                    "Verify Your Email", 
                    "Welcome to Project Minerva! Please verify your email address to activate your account and begin your journey.", 
                    verifyLink, 
                    "Verify Email"
                );
                
                await _emailService.SendEmailAsync(model.Email, "Verify Your Email - Project Minerva", emailBody);
                
                TempData["SuccessMessage"] = "Account created successfully. Please check your email to verify your account.";
                return RedirectToAction("Login", "Account");
            }
            catch(InvalidDataException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = Resources.Messages.Errors.ServerError;
            }
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> SignOutUser()
        {
            await this._signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var plainToken = _userService.GeneratePasswordResetToken(model.Email);
                    if (!string.IsNullOrEmpty(plainToken))
                    {
                        var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = plainToken }, Request.Scheme);
                        var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                            "Reset Your Password",
                            "We received a request to reset the password for your Project Minerva account. Click the button below to securely choose a new one.",
                            resetLink,
                            "Reset Password"
                        );
                        await _emailService.SendEmailAsync(model.Email, "Reset Your Password - Project Minerva", emailBody);
                    }
                    model.EmailSent = true;
                }
                catch (InvalidOperationException ex) when (ex.Message.StartsWith("COOLDOWN:"))
                {
                    var secondsLeft = int.Parse(ex.Message.Split(':')[1]);
                    model.CooldownSecondsRemaining = secondsLeft;
                }
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token, string email)
        {
            if (token == null || email == null)
            {
                ModelState.AddModelError("", "Invalid password reset token");
            }
            return View(new ResetPasswordViewModel { Token = token, Email = email });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = _userService.ResetPassword(model.Email, model.Token, model.NewPassword);
                if (success)
                {
                    var loginLink = Url.Action("Login", "Account", null, Request.Scheme);
                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Password Changed Successfully",
                        "Your password has been changed successfully. If you did not make this change, please contact support immediately.",
                        loginLink,
                        "Log In"
                    );
                    await _emailService.SendEmailAsync(model.Email, "Password Changed Successfully - Project Minerva", emailBody);

                    TempData["SuccessMessage"] = "Your password has been reset successfully. Please log in.";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid or expired token. Please try requesting a new password reset.");
                }
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult VerifyEmail(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Invalid verification link.";
                return RedirectToAction("Login", "Account");
            }

            var success = _userService.VerifyEmail(email, token);
            if (success)
            {
                TempData["SuccessMessage"] = "Your email has been successfully verified! You can now log in.";
                return RedirectToAction("Login", "Account");
            }
            
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResendVerification()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResendVerification(ResendVerificationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var token = _userService.GenerateEmailVerificationToken(model.Email);
                if (!string.IsNullOrEmpty(token))
                {
                    var verifyLink = Url.Action("VerifyEmail", "Account", new { email = model.Email, token = token }, Request.Scheme);
                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Verify Your Email", 
                        "We received a request to resend your verification link. Please verify your email address to activate your account and begin your journey.", 
                        verifyLink, 
                        "Verify Email"
                    );
                    
                    await _emailService.SendEmailAsync(model.Email, "Verify Your Email - Project Minerva", emailBody);
                }
                
                // Always set EmailSent = true to prevent email enumeration
                model.EmailSent = true;
            }
            return View(model);
        }

    }
}
