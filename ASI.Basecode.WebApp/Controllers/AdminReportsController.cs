using System;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASI.Basecode.WebApp.Controllers
{
    // You can use [Route("Admin/Reports/[action]")] if you want to override default routing
    // For now, adhering to standard MVC convention: /AdminReports/Index
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : Controller
    {
        private readonly IReportService _reportService;

        public AdminReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Set default date ranges for the hub forms
            var model = new ReportsHubViewModel
            {
                BorrowingRequest = new ReportRequestModel
                {
                    StartDate = DateTime.Today.AddMonths(-1),
                    EndDate = DateTime.Today
                },
                MemberRequest = new ReportRequestModel
                {
                    StartDate = DateTime.Today.AddMonths(-1),
                    EndDate = DateTime.Today
                }
            };
            return View("~/Views/Admin/Reports/Index.cshtml", model);
        }

        [HttpGet]
        public IActionResult BorrowingPreview(DateTime startDate, DateTime endDate)
        {
            var data = _reportService.GetBorrowingReportData(startDate, endDate);
            return View("~/Views/Admin/Reports/BorrowingPreview.cshtml", data);
        }

        [HttpGet]
        public IActionResult InventoryPreview()
        {
            var data = _reportService.GetInventoryReportData();
            return View("~/Views/Admin/Reports/InventoryPreview.cshtml", data);
        }

        [HttpGet]
        public IActionResult MemberPreview(DateTime startDate, DateTime endDate)
        {
            var data = _reportService.GetMemberReportData(startDate, endDate);
            return View("~/Views/Admin/Reports/MemberPreview.cshtml", data);
        }

        [HttpGet]
        public IActionResult ExportBorrowing(DateTime startDate, DateTime endDate)
        {
            var endOfDay = endDate.Date.AddDays(1).AddTicks(-1);
            var pdfBytes = _reportService.GenerateBorrowingReportPdf(startDate, endOfDay);
            return File(pdfBytes, "application/pdf", $"BorrowingReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        [HttpGet]
        public IActionResult ExportInventory()
        {
            var pdfBytes = _reportService.GenerateInventoryReportPdf();
            return File(pdfBytes, "application/pdf", $"InventoryReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ExportMember(DateTime startDate, DateTime endDate)
        {
            var endOfDay = endDate.Date.AddDays(1).AddTicks(-1);
            var pdfBytes = _reportService.GenerateMemberReportPdf(startDate, endOfDay);
            return File(pdfBytes, "application/pdf", $"MemberReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    }
}
