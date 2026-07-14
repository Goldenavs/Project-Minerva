using Microsoft.AspNetCore.Mvc;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models.Admin;
using ASI.Basecode.WebApp.Models.Shared;
using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using ASI.Basecode.Services.Helpers;
using System.Threading.Tasks;
namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminLogService _adminLogService;
        private readonly IConfiguration _configuration;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IGenreService _genreService;
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IEmailService _emailService;

        public AdminController(
            IAdminLogService adminLogService, 
            IConfiguration configuration,
            ISystemSettingsService systemSettingsService,
            IGenreService genreService,
            IUserService userService,
            IBookService bookService,
            ILoanService loanService,
            IEmailService emailService)
        {
            _adminLogService = adminLogService;
            _configuration = configuration;
            _systemSettingsService = systemSettingsService;
            _genreService = genreService;
            _userService = userService;
            _bookService = bookService;
            _loanService = loanService;
            _emailService = emailService;
        }

        public IActionResult Dashboard(int topN = 5, int trendMonths = 6)
        {
            var inventoryOverview = _bookService.GetInventoryStatusOverview();
            
            var end = DateTime.UtcNow;
            var start = end.AddMonths(-trendMonths);
            var currentTrend = _loanService.GetBorrowingTrends(start, end, "Monthly");
            var currentTotal = currentTrend.Sum(t => t.BorrowCount);

            var previousStart = start.AddMonths(-trendMonths);
            var previousEnd = start;
            var previousTrend = _loanService.GetBorrowingTrends(previousStart, previousEnd, "Monthly");
            var previousTotal = previousTrend.Sum(t => t.BorrowCount);

            double percentageChange = 0;
            if (previousTotal > 0)
            {
                percentageChange = ((double)(currentTotal - previousTotal) / previousTotal) * 100;
            }
            else if (currentTotal > 0)
            {
                percentageChange = 100;
            }

            var viewModel = new AdminDashboardViewModel
            {
                TotalUniqueTitles = _bookService.GetTotalUniqueTitles(),
                TotalPhysicalCopies = _bookService.GetTotalPhysicalCopies(),
                ActiveLoans = _loanService.GetActiveLoansCount(),
                OverdueItems = _loanService.GetOverdueItemsCount(),
                
                InventoryStatus = new ASI.Basecode.Services.ServiceModels.InventoryStatusStat
                {
                    AvailableCount = inventoryOverview.Available,
                    BorrowedCount = inventoryOverview.Borrowed
                },
                BorrowingTrend = currentTrend,
                BorrowingTrendPercentageChange = percentageChange,
                BorrowingTrendIsPositive = percentageChange >= 0,
                TopBorrowedBooks = _loanService.GetTopBorrowedBooks(topN),
                RecentActivity = _adminLogService.GetRecentActivity(5),
                
                SelectedTopN = topN,
                SelectedTrendMonths = trendMonths
            };

            return View(viewModel);
        }

        public IActionResult AuditTrail(string searchQuery, string actionFilter, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            if (!Request.Query.ContainsKey("startDate") && !Request.Query.ContainsKey("endDate"))
            {
                startDate = DateTime.Today.AddDays(-7);
                endDate = DateTime.Today;
            }

            int pageSize = _configuration.GetValue<int>("AppSettings:PageSize", 10);

            var result = _adminLogService.GetAuditLogs(searchQuery, actionFilter, startDate, endDate, page, pageSize);

            var viewModel = new AuditTrailViewModel
            {
                Logs = result.Data,
                SearchQuery = searchQuery,
                ActionFilter = actionFilter,
                StartDate = startDate,
                EndDate = endDate,
                Pagination = new PaginationMeta
                {
                    CurrentPage = page,
                    TotalPages = result.TotalPages,
                    TotalItems = result.TotalCount,
                    ItemsPerPage = pageSize
                }
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult ExportLogsCsv(DateTime? exportStartDate, DateTime? exportEndDate)
        {
            var fileBytes = _adminLogService.ExportAuditLogsCsv(exportStartDate, exportEndDate);
            var fileName = $"AuditLogs_{DateTime.Now:yyyyMMddHHmmss}.csv";
            return File(fileBytes, "text/csv", fileName);
        }

        [HttpGet]
        public IActionResult CheckLogsExist(DateTime? startDate, DateTime? endDate)
        {
            var result = _adminLogService.GetAuditLogs(null, null, startDate, endDate, 1, 1);
            return Json(new { hasLogs = result.TotalCount > 0 });
        }



        [HttpGet]
        public IActionResult Settings(int page = 1)
        {
            var allGenres = _genreService.GetGenres();
            int pageSize = 10;
            var paginatedGenres = allGenres.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var viewModel = new AdminSettingsViewModel
            {
                SystemSettings = _systemSettingsService.GetSystemSettings(),
                Genres = paginatedGenres,
                Pagination = new PaginationMeta
                {
                    CurrentPage = page,
                    TotalPages = (int)Math.Ceiling(allGenres.Count / (double)pageSize),
                    TotalItems = allGenres.Count,
                    ItemsPerPage = pageSize,
                    PageParameterName = "page"
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult UpdateSettings(AdminSettingsViewModel model)
        {
            if (model.SystemSettings != null)
            {
                _systemSettingsService.UpdateSystemSetting(model.SystemSettings);

                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, ASI.Basecode.Resources.Constants.Enums.AdminAction.SystemSettingsUpdated, "System Configuration", "N/A");
                }

                TempData["SuccessMessage"] = "System settings updated successfully.";
            }

            return RedirectToAction("Settings");
        }

        [HttpPost]
        public IActionResult SaveGenre(GenreFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var genreData = new ASI.Basecode.Services.ServiceModels.GenreViewModel
                {
                    Name = model.Name,
                    Description = model.Description
                };

                if (model.Id.HasValue)
                {
                    genreData.Id = model.Id.Value;
                    _genreService.UpdateGenre(genreData);

                    if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                    {
                        _adminLogService.LogAction(adminId, ASI.Basecode.Resources.Constants.Enums.AdminAction.GenreUpdated, model.Name, model.Id.Value.ToString());
                    }

                    TempData["SuccessMessage"] = "Genre updated successfully.";
                }
                else
                {
                    _genreService.AddGenre(genreData);

                    if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                    {
                        _adminLogService.LogAction(adminId, ASI.Basecode.Resources.Constants.Enums.AdminAction.GenreCreated, model.Name, "N/A");
                    }

                    TempData["SuccessMessage"] = "Genre added successfully.";
                }
            }

            return RedirectToAction("Settings");
        }

        [HttpPost]
        public IActionResult DeleteGenre(int id)
        {
            try
            {
                var genre = _genreService.GetGenreById(id);
                var genreName = genre != null ? genre.Name : "Unknown Genre";

                _genreService.DeleteGenre(id);

                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, ASI.Basecode.Resources.Constants.Enums.AdminAction.GenreDeleted, genreName, id.ToString());
                }

                return Json(new { success = true, message = "Genre deleted successfully." });
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Json(new { success = false, message = "Cannot delete genre because it is currently assigned to one or more books." });
                }
                return Json(new { success = false, message = "Failed to delete genre." });
            }
        }

        [HttpGet]
        public IActionResult Profile([FromQuery] bool edit = false)
        {
            var userIdString = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _userService.GetUserById(userId);
            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new AdminProfileViewModel
            {
                ProfileInfo = new ASI.Basecode.Services.ServiceModels.UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    IsEmailVerified = user.IsEmailVerified,
                    CreatedTime = user.CreatedAt,
                    Address = user.Address
                },
                IsEditMode = edit
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminProfileViewModel model)
        {
            var userIdString = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Repopulate ProfileInfo for the view in case of validation failure
            var user = _userService.GetUserById(userId);
            if (user != null)
            {
                model.ProfileInfo = new ASI.Basecode.Services.ServiceModels.UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    IsEmailVerified = user.IsEmailVerified,
                    CreatedTime = user.CreatedAt,
                    Address = user.Address
                };
            }

            if (!ModelState.IsValid)
            {
                return View("Profile", model);
            }

            var success = _userService.ChangePassword(userId, model.ChangePasswordForm.CurrentPassword, model.ChangePasswordForm.NewPassword);

            if (success)
            {
                var userForEmail = _userService.GetUserById(userId);
                if (userForEmail != null)
                {
                    var loginLink = Url.Action("Login", "Account", null, Request.Scheme);
                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Password Changed Successfully",
                        "Your password has been changed successfully. If you did not make this change, please contact an administrator immediately.",
                        loginLink,
                        "Log In"
                    );
                    await _emailService.SendEmailAsync(userForEmail.Email, "Password Changed Successfully - Project Minerva", emailBody);
                }

                TempData["SuccessMessage"] = "Password changed successfully.";
                return RedirectToAction("Profile");
            }

            ModelState.AddModelError("ChangePasswordForm.CurrentPassword", "Incorrect current password.");
            return View("Profile", model);
        }

        [HttpPost]
        public IActionResult UpdateProfile(AdminProfileViewModel model)
        {
            var userIdString = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            ModelState.Remove("ChangePasswordForm.CurrentPassword");
            ModelState.Remove("ChangePasswordForm.NewPassword");
            ModelState.Remove("ChangePasswordForm.ConfirmPassword");

            if (!ModelState.IsValid)
            {
                var user = _userService.GetUserById(userId);
                if (user != null)
                {
                    model.ProfileInfo.Email = user.Email;
                    model.ProfileInfo.Role = user.Role;
                    model.ProfileInfo.IsActive = user.IsActive;
                    model.ProfileInfo.CreatedTime = user.CreatedAt;
                }
                model.IsEditMode = true;
                return View("Profile", model);
            }

            var success = _userService.UpdateUserProfile(userId, model.ProfileInfo);
            
            if (success)
            {
                if (Guid.TryParse(userIdString, out var adminId))
                {
                    _adminLogService.LogAction(adminId, ASI.Basecode.Resources.Constants.Enums.AdminAction.SystemSettingsUpdated, "Admin Profile", userIdString);
                }

                TempData["SuccessMessage"] = "Profile updated successfully.";
            }

            return RedirectToAction("Profile");
        }
    }
}
