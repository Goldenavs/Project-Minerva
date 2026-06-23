using ASI.Basecode.Data.Models;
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
            var loginResult = _userService.AuthenticateUser(model.Email, model.Password, ref user);

            if (loginResult == LoginResult.Success)
            {
                await this._signInManager.SignInAsync(user);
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
                TempData["ErrorMessage"] = "Incorrect Email or Password";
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
                var emailBody = GetStyledEmailTemplate(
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
                var plainToken = _userService.GeneratePasswordResetToken(model.Email);
                if (!string.IsNullOrEmpty(plainToken))
                {
                    var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = plainToken }, Request.Scheme);
                    var emailBody = GetStyledEmailTemplate(
                        "Reset Your Password", 
                        "We received a request to reset the password for your Project Minerva account. Click the button below to securely choose a new one.", 
                        resetLink, 
                        "Reset Password"
                    );
                    
                    await _emailService.SendEmailAsync(model.Email, "Reset Your Password - Project Minerva", emailBody);
                }
                
                model.EmailSent = true;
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
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = _userService.ResetPassword(model.Email, model.Token, model.NewPassword);
                if (success)
                {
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
                    var emailBody = GetStyledEmailTemplate(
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

        private string GetStyledEmailTemplate(string title, string message, string actionUrl, string actionText)
        {
            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8' />
                <link rel='preconnect' href='https://fonts.googleapis.com'>
                <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
                <link href='https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;500;600;700&display=swap' rel='stylesheet'>
            </head>
            <body style=""margin: 0; padding: 0; background-color: #121212; font-family: 'Outfit', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #ffffff; text-align: center;"">
                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""background-color: #121212; width: 100%;"">
                    <tr>
                        <td align=""center"" style=""padding: 40px 20px;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""max-width: 500px; background-color: #1e1e1e; border: 1px solid rgba(255,255,255,0.05); border-radius: 16px; box-shadow: 0 8px 32px rgba(0,0,0,0.4);"">
                                <tr>
                                    <td align=""center"" style=""padding: 40px 32px;"">
                                        <h2 style=""margin: 0 0 16px 0; color: #ffffff; font-size: 24px; font-weight: 600;"">{title}</h2>
                                        <p style=""margin: 0 0 32px 0; color: #b3b3b3; font-size: 16px; line-height: 1.5;"">{message}</p>
                                        <a href=""{actionUrl}"" style=""display: inline-block; background: linear-gradient(135deg, #f9a826, #e8611a); color: #ffffff; text-decoration: none; padding: 14px 28px; border-radius: 8px; font-weight: 600; font-size: 16px; text-align: center;"">{actionText}</a>
                                        <p style=""margin: 32px 0 0 0; color: #666666; font-size: 14px; line-height: 1.5;"">
                                            If you did not request this, please ignore this email.<br/>
                                            <strong style=""color: #888888;"">Project Minerva Team</strong>
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>";
        }
    }
}
