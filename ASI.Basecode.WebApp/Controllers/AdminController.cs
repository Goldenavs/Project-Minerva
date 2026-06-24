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

        public AdminController(IAdminLogService adminLogService, IConfiguration configuration)
        {
            _adminLogService = adminLogService;
            _configuration = configuration;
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

        public IActionResult Settings()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }
    }
}
