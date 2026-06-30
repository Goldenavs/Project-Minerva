using System;
using Microsoft.AspNetCore.Mvc;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Admin;

namespace ASI.Basecode.WebApp.Controllers
{
    // You can use [Route("Admin/Reports/[action]")] if you want to override default routing
    // For now, adhering to standard MVC convention: /AdminReports/Index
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
                    StartDate = DateTime.Today.AddDays(-30), 
                    EndDate = DateTime.Today 
                },
                MemberRequest = new ReportRequestModel 
                { 
                    StartDate = DateTime.Today.AddDays(-30), 
                    EndDate = DateTime.Today 
                }
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult BorrowingPreview(DateTime startDate, DateTime endDate)
        {
            var data = _reportService.GetBorrowingReportData(startDate, endDate);
            return View(data);
        }

        [HttpGet]
        public IActionResult InventoryPreview()
        {
            var data = _reportService.GetInventoryReportData();
            return View(data);
        }

        [HttpGet]
        public IActionResult MemberPreview(DateTime startDate, DateTime endDate)
        {
            var data = _reportService.GetMemberReportData(startDate, endDate);
            return View(data);
        }

        [HttpGet]
        public IActionResult ExportBorrowing(DateTime startDate, DateTime endDate)
        {
            var pdfBytes = _reportService.GenerateBorrowingReportPdf(startDate, endDate);
            return File(pdfBytes, "application/pdf", $"BorrowingReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        [HttpGet]
        public IActionResult ExportInventory()
        {
            var pdfBytes = _reportService.GenerateInventoryReportPdf();
            return File(pdfBytes, "application/pdf", $"InventoryReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        [HttpGet]
        public IActionResult ExportMember(DateTime startDate, DateTime endDate)
        {
            var pdfBytes = _reportService.GenerateMemberReportPdf(startDate, endDate);
            return File(pdfBytes, "application/pdf", $"MemberReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    }
}
