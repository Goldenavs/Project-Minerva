using System;
using System.Collections.Generic;
using System.Linq;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.EntityFrameworkCore;
using CsvHelper;
using CsvHelper.Configuration;
using System.IO;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Services
{
    public class AuditLogExportCsvRecord
    {
        public string Timestamp { get; set; }
        public string AdminName { get; set; }
        public string Action { get; set; }
        public string Description { get; set; }
    }

    public class AdminLogService : IAdminLogService
    {
        private readonly IAdminLogRepository _adminLogRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminLogService(IAdminLogRepository adminLogRepository, IHttpContextAccessor httpContextAccessor)
        {
            _adminLogRepository = adminLogRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public void LogAction(AdminAction action, string targetEntity, string targetId)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst("UserId")?.Value;
            if (Guid.TryParse(userIdClaim, out var adminId))
            {
                var log = new AdminLog
                {
                    UserId = adminId,
                    Action = action.ToString(),
                    TargetEntity = targetEntity ?? "System",
                    TargetID = targetId ?? "N/A",
                    Timestamp = DateTime.UtcNow
                };

                _adminLogRepository.AddLog(log);
            }
        }

        public (List<AuditLogItem> Data, int TotalCount, int TotalPages) GetAuditLogs(string searchQuery, string actionFilter, DateTime? startDate, DateTime? endDate, int page, int pageSize)
        {
            var logsQuery = _adminLogRepository.GetLogs().Include(l => l.AdminUser).AsQueryable();

            if (!string.IsNullOrEmpty(actionFilter) && Enum.TryParse<AdminAction>(actionFilter, out var parsedAction))
            {
                var actionStr = parsedAction.ToString();
                logsQuery = logsQuery.Where(l => l.Action == actionStr);
            }

            if (startDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.Timestamp >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.Timestamp <= endDate.Value.Date.AddDays(1).AddTicks(-1));
            }

            if (!string.IsNullOrEmpty(searchQuery))
            {
                var lowerSearch = searchQuery.ToLower();
                logsQuery = logsQuery.Where(l => 
                    l.Action.ToLower().Contains(lowerSearch) || 
                    l.TargetEntity.ToLower().Contains(lowerSearch) ||
                    l.AdminUser.FirstName.ToLower().Contains(lowerSearch) ||
                    l.AdminUser.LastName.ToLower().Contains(lowerSearch)
                );
            }

            var totalCount = logsQuery.Count();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var paginatedLogs = logsQuery
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var mappedLogs = paginatedLogs.Select(l => new AuditLogItem
            {
                Id = l.Id,
                AdminName = $"{l.AdminUser.FirstName} {l.AdminUser.LastName}",
                Action = l.Action,
                Timestamp = DateTime.SpecifyKind(l.Timestamp, DateTimeKind.Utc).ToLocalTime(),
                Description = GenerateDescription(l.Action, l.TargetEntity, l.TargetID)
            }).ToList();

            return (mappedLogs, totalCount, totalPages);
        }

        public byte[] ExportAuditLogsCsv(DateTime? startDate, DateTime? endDate)
        {
            var logsQuery = _adminLogRepository.GetLogs().Include(l => l.AdminUser).AsQueryable();

            if (startDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.Timestamp >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.Timestamp <= endDate.Value.Date.AddDays(1).AddTicks(-1));
            }

            var exportRecords = logsQuery
                .OrderByDescending(l => l.Timestamp)
                .ToList()
                .Select(l => new AuditLogExportCsvRecord
                {
                    Timestamp = DateTime.SpecifyKind(l.Timestamp, DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd hh:mm:ss tt"),
                    AdminName = $"{l.AdminUser.FirstName} {l.AdminUser.LastName}",
                    Action = l.Action,
                    Description = GenerateDescription(l.Action, l.TargetEntity, l.TargetID)
                }).ToList();

            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteRecords(exportRecords);
            writer.Flush();
            return memoryStream.ToArray();
        }

        private string GenerateDescription(string actionString, string targetEntity, string targetId)
        {
            if (!Enum.TryParse<AdminAction>(actionString, out var action))
                return $"Action '{actionString}' on {targetEntity}";

            return action switch
            {
                AdminAction.BookCreated => $"Added new book: {targetEntity} (ID: {targetId})",
                AdminAction.BookUpdated => $"Updated book details for: {targetEntity} (ID: {targetId})",
                AdminAction.BookDeleted => $"Deleted book: {targetEntity} (ID: {targetId})",
                AdminAction.BookStatusChanged => $"Changed status of book copy: {targetEntity} (Accession: {targetId})",
                AdminAction.BulkBooksImported => $"Bulk imported books from file",
                AdminAction.CopiesAdded => $"Added copies to book: {targetEntity} (ID: {targetId})",
                AdminAction.LoanMarkedReturned => $"Marked loan for {targetEntity} as returned (Loan ID: {targetId})",
                AdminAction.LoanMarkedLost => $"Marked loan for {targetEntity} as lost (Loan ID: {targetId})",
                AdminAction.MemberFinesCleared => $"Cleared all fines for member: {targetEntity} (User ID: {targetId})",
                AdminAction.SystemSettingsUpdated => $"Updated system configuration settings",
                AdminAction.GenreCreated => $"Created new genre: {targetEntity}",
                AdminAction.GenreUpdated => $"Updated genre: {targetEntity}",
                AdminAction.GenreDeleted => $"Deleted genre: {targetEntity}",
                AdminAction.ProfileUpdated => $"Updated admin profile (User ID: {targetId})",
                _ => $"{action} on {targetEntity} ({targetId})"
            };
        }

        // --- DASHBOARD ---
        public List<RecentActivityItem> GetRecentActivity(int count = 5)
        {
            var logs = _adminLogRepository.GetLogs()
                .OrderByDescending(l => l.Timestamp)
                .Take(count)
                .ToList();

            return logs.Select(l => new RecentActivityItem
            {
                Description = GenerateDescription(l.Action, l.TargetEntity, l.TargetID),
                Timestamp = DateTime.SpecifyKind(l.Timestamp, DateTimeKind.Utc).ToLocalTime(),
                IconClass = GetIconClassForAction(l.Action)
            }).ToList();
        }

        private string GetIconClassForAction(string actionString)
        {
            if (!Enum.TryParse<AdminAction>(actionString, out var action))
                return "bi bi-info-circle"; // Default

            return action switch
            {
                AdminAction.BookCreated or AdminAction.CopiesAdded or AdminAction.BulkBooksImported => "bi bi-plus-circle text-success",
                AdminAction.BookUpdated or AdminAction.BookStatusChanged => "bi bi-pencil-square text-primary",
                AdminAction.BookDeleted => "bi bi-trash text-danger",
                AdminAction.LoanMarkedReturned => "bi bi-arrow-return-left text-success",
                AdminAction.LoanMarkedLost => "bi bi-exclamation-triangle text-danger",
                AdminAction.MemberFinesCleared => "bi bi-cash-coin text-success",
                AdminAction.SystemSettingsUpdated => "bi bi-gear text-secondary",
                AdminAction.GenreCreated or AdminAction.GenreUpdated or AdminAction.GenreDeleted => "bi bi-tags text-info",
                AdminAction.ProfileUpdated => "bi bi-person-gear text-primary",
                _ => "bi bi-info-circle"
            };
        }
    }
}
