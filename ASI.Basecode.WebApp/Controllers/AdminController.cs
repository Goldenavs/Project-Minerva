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
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;

        public AdminController(
            IAdminLogService adminLogService, 
            IConfiguration configuration,
            ISystemSettingsService systemSettingsService,
            IGenreService genreService,
            IUserService userService,
            IBookService bookService,
            ILoanService loanService)
        {
            _adminLogService = adminLogService;
            _configuration = configuration;
            _systemSettingsService = systemSettingsService;
            _genreService = genreService;
            _userService = userService;
            _bookService = bookService;
            _loanService = loanService;
        }

        public IActionResult Dashboard(int topN = 5, int trendMonths = 6)
        {
            var inventoryOverview = _bookService.GetInventoryStatusOverview();
            
            var end = DateTime.UtcNow;
            var start = end.AddMonths(-trendMonths);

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
                BorrowingTrend = _loanService.GetBorrowingTrends(start, end, "Monthly"),
                TopBorrowedBooks = _loanService.GetTopBorrowedBooks(topN),
                RecentActivity = _adminLogService.GetRecentActivity(5),
                
                SelectedTopN = topN,
                SelectedTrendMonths = trendMonths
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
            return View("Reports/Index");
        }

        // BACKEND NOTE: Implement real data aggregation here to replace mock data.
        // BACKEND NOTE: Also implement PDF export endpoints (e.g., ExportBorrowingPdf) using QuestPDF and ScottPlot.
        // TEMP: Added for UI testing. Backend dev needs to implement real data aggregation here.
        public IActionResult BorrowingPreview(DateTime? startDate, DateTime? endDate)
        {
            var viewModel = new BorrowingReportViewModel
            {
                StartDate = startDate ?? new DateTime(2026, 6, 1),
                EndDate = endDate ?? new DateTime(2026, 6, 30),
                TotalLoans = 399,
                OnTimeReturnRate = 80.2,
                OverdueRate = 13.4,
                FinesCollected = 1247m,
                LoanStatusDistribution = new ASI.Basecode.Services.ServiceModels.LoanStatusDistribution
                {
                    Returned = 249,
                    Active = 89,
                    Overdue = 54,
                    Lost = 12
                },
                TopBorrowedBooks = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TopBookData>
                {
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "The Great Novel", BorrowCount = 45 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Science Explained", BorrowCount = 38 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "History Chronicles", BorrowCount = 32 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Mystery Tales", BorrowCount = 28 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Adventure Stories", BorrowCount = 24 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Code & Beyond", BorrowCount = 21 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Leaf & Light", BorrowCount = 19 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "The Secret Lives", BorrowCount = 17 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Poetry Collection", BorrowCount = 15 },
                    new ASI.Basecode.Services.ServiceModels.TopBookData { Title = "Classics Anthology", BorrowCount = 12 }
                },
                BorrowingTrend = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TimeTrendData>
                {
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Jan", Count = 312 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Feb", Count = 287 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Mar", Count = 401 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Apr", Count = 356 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "May", Count = 428 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Jun", Count = 389 }
                },
                RecentActivity = new System.Collections.Generic.List<RecentActivityData>
                {
                    new RecentActivityData { Action = "Deleted", ActionType = "Deleted", Description = "Book \"Lost Archives\"" },
                    new RecentActivityData { Action = "Waived", ActionType = "Waived", Description = "Fines for Robert Chen" },
                    new RecentActivityData { Action = "Created", ActionType = "Created", Description = "Book \"Leaf & Light\"" }
                }
            };

            return View("Reports/BorrowingPreview", viewModel);
        }

        // BACKEND NOTE: Implement real data aggregation here to replace mock data.
        // BACKEND NOTE: Also implement PDF export endpoints (e.g., ExportMemberPdf) using QuestPDF and ScottPlot.
        // TEMP: Added for UI testing. Backend dev needs to implement real data aggregation here.
        public IActionResult MemberPreview(DateTime? startDate, DateTime? endDate)
        {
            var viewModel = new MemberReportViewModel
            {
                StartDate = startDate ?? new DateTime(2026, 6, 1),
                EndDate = endDate ?? new DateTime(2026, 6, 30),
                TotalMembers = 2847,
                ActiveMembers = 2839,
                SuspendedMembers = 8,
                NewRegistrations = 34,
                RegistrationTrend = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TimeTrendData>
                {
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Jan", Count = 2541 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Feb", Count = 2604 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Mar", Count = 2689 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Apr", Count = 2742 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "May", Count = 2801 },
                    new ASI.Basecode.Services.ServiceModels.TimeTrendData { Label = "Jun", Count = 2847 }
                },
                TopBorrowers = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TopMemberData>
                {
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "James Alvarez", TotalLoans = 14 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Mei Zhang", TotalLoans = 11 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Daniel Okafor", TotalLoans = 10 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Aisha Patel", TotalLoans = 9 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Robert Chen", TotalLoans = 8 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Carlos Reyes", TotalLoans = 7 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Priya Nair", TotalLoans = 6 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Sarah Mitchell", TotalLoans = 6 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Tom Richards", TotalLoans = 5 },
                    new ASI.Basecode.Services.ServiceModels.TopMemberData { MemberName = "Linda Foster", TotalLoans = 4 }
                },
                TopUnpaidFines = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.TopFinesData>
                {
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Robert Chen", UnpaidAmount = 45.49m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Priya Nair", UnpaidAmount = 32.00m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Carlos Reyes", UnpaidAmount = 12.50m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Tom Richards", UnpaidAmount = 8.75m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Linda Foster", UnpaidAmount = 6.00m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Grace Okonkwo", UnpaidAmount = 5.50m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Mark Sullivan", UnpaidAmount = 4.25m },
                    new ASI.Basecode.Services.ServiceModels.TopFinesData { MemberName = "Yuki Tanaka", UnpaidAmount = 3.00m }
                },
                RecentSuspensions = new System.Collections.Generic.List<RecentSuspensionData>
                {
                    new RecentSuspensionData { MemberName = "John Doe", Reason = "Max Overdue" }
                }
            };

            return View("Reports/MemberPreview", viewModel);
        }

        // BACKEND NOTE: Implement real data aggregation here to replace mock data.
        // BACKEND NOTE: Also implement PDF export endpoints (e.g., ExportInventoryPdf) using QuestPDF and ScottPlot.
        // TEMP: Added for UI testing. Backend dev needs to implement real data aggregation here.
        public IActionResult InventoryPreview()
        {
            var viewModel = new InventoryReportViewModel
            {
                GeneratedAt = DateTime.Now,
                UniqueTitles = 1248,
                PhysicalCopies = 4712,
                AvailabilityRate = 72.2,
                AverageReplacementPrice = 28.40m,
                StatusDistribution = new ASI.Basecode.Services.ServiceModels.CopyStatusDistribution
                {
                    Available = 3401,
                    AllBorrowed = 1037,
                    Discontinued = 274
                },
                BooksPerGenre = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.GenreCountData>
                {
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Fiction", TitleCount = 312 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Non-Fiction", TitleCount = 198 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Science", TitleCount = 154 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "History", TitleCount = 143 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Technology", TitleCount = 128 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Biography", TitleCount = 97 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Classics", TitleCount = 86 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Religion", TitleCount = 76 },
                    new ASI.Basecode.Services.ServiceModels.GenreCountData { Genre = "Psychology", TitleCount = 59 }
                },
                DiscontinuedCopies = new System.Collections.Generic.List<ASI.Basecode.Services.ServiceModels.DiscontinuedCopyItem>(),
                HealthIssues = new System.Collections.Generic.List<InventoryHealthData>
                {
                    new InventoryHealthData { Issue = "Missing/Lost Copies", ItemsAffected = "42 items" },
                    new InventoryHealthData { Issue = "Damaged Copies needing review", ItemsAffected = "15 items" }
                },
                RecentAdditions = new System.Collections.Generic.List<RecentAdditionData>
                {
                    new RecentAdditionData { Title = "Leaf & Light", Quantity = 5 },
                    new RecentAdditionData { Title = "A Brief History", Quantity = 2 }
                }
            };

            return View("Reports/InventoryPreview", viewModel);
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
