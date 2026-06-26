using Microsoft.AspNetCore.Mvc;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models.Admin;
using ASI.Basecode.WebApp.Models.Shared;
using System;
using Microsoft.Extensions.Configuration;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminLogService _adminLogService;
        private readonly IConfiguration _configuration;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IGenreService _genreService;
        private readonly IUserService _userService;

        public AdminController(
            IAdminLogService adminLogService, 
            IConfiguration configuration,
            ISystemSettingsService systemSettingsService,
            IGenreService genreService,
            IUserService userService)
        {
            _adminLogService = adminLogService;
            _configuration = configuration;
            _systemSettingsService = systemSettingsService;
            _genreService = genreService;
            _userService = userService;
        }

        public IActionResult Dashboard()
        {
            // DUMMY DATA: To prevent NullReferenceException until backend wires up actual DB logic
            var viewModel = new AdminDashboardViewModel
            {
                TotalUniqueTitles = 1248,
                TotalPhysicalCopies = 4712,
                ActiveLoans = 389,
                OverdueItems = 23,
                InventoryStatus = new ASI.Basecode.Services.ServiceModels.InventoryStatusStat { AvailableCount = 9234, BorrowedCount = 3111 },
                BorrowingTrend = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint>
                {
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 1, 1), BorrowCount = 400 },
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 2, 1), BorrowCount = 600 },
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 3, 1), BorrowCount = 800 },
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 4, 1), BorrowCount = 700 },
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 5, 1), BorrowCount = 950 },
                    new ASI.Basecode.Services.ServiceModels.BorrowingTrendPoint { Date = new DateTime(2026, 6, 1), BorrowCount = 1200 }
                },
                TopBorrowedBooks = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TopBorrowedBook>
                {
                    new ASI.Basecode.Services.ServiceModels.TopBorrowedBook { Title = "The Great Novel", BorrowCount = 45 },
                    new ASI.Basecode.Services.ServiceModels.TopBorrowedBook { Title = "Science Explained", BorrowCount = 38 },
                    new ASI.Basecode.Services.ServiceModels.TopBorrowedBook { Title = "History Chronicles", BorrowCount = 32 }
                },
                RecentActivity = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.RecentActivityItem>
                {
                    new ASI.Basecode.Services.ServiceModels.RecentActivityItem { Description = "Book borrowed by John Doe", Timestamp = DateTime.Now.AddMinutes(-2), IconClass = "bi-journal-arrow-up" },
                    new ASI.Basecode.Services.ServiceModels.RecentActivityItem { Description = "New member Jane Smith", Timestamp = DateTime.Now.AddMinutes(-5), IconClass = "bi-person-plus" },
                    new ASI.Basecode.Services.ServiceModels.RecentActivityItem { Description = "Overdue returned by Bob", Timestamp = DateTime.Now.AddMinutes(-12), IconClass = "bi-exclamation-circle" }
                }
            };

            return View(viewModel);
        }

        public IActionResult AuditTrail(string searchQuery, string actionFilter, DateTime? startDate, DateTime? endDate, int page = 1)
        {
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

        public IActionResult Reports()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Settings()
        {
            var viewModel = new AdminSettingsViewModel
            {
                SystemSettings = _systemSettingsService.GetSystemSettings(),
                Genres = _genreService.GetGenres()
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
        public IActionResult ChangePassword(AdminProfileViewModel model)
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
                TempData["SuccessMessage"] = "Password changed successfully.";
                return RedirectToAction("Profile");
            }

            ModelState.AddModelError("ChangePasswordForm.CurrentPassword", "Incorrect current password.");
            return View("Profile", model);
        }

        [HttpPost]
        public IActionResult UpdateProfile(ASI.Basecode.Services.ServiceModels.UserViewModel model)
        {
            var userIdString = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var success = _userService.UpdateUserProfile(userId, model);
            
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
