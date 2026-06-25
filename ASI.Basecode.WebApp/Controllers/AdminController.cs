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

        public AdminController(
            IAdminLogService adminLogService, 
            IConfiguration configuration,
            ISystemSettingsService systemSettingsService,
            IGenreService genreService)
        {
            _adminLogService = adminLogService;
            _configuration = configuration;
            _systemSettingsService = systemSettingsService;
            _genreService = genreService;
        }

        public IActionResult Dashboard()
        {
            return View();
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

        public IActionResult Profile()
        {
            return View();
        }
    }
}
