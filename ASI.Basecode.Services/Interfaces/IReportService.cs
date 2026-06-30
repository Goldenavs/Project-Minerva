using System;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IReportService
    {
        BorrowingReportViewModel GetBorrowingReportData(DateTime startDate, DateTime endDate);
        InventoryReportViewModel GetInventoryReportData();
        MemberReportViewModel GetMemberReportData(DateTime startDate, DateTime endDate);

        byte[] GenerateBorrowingReportPdf(DateTime startDate, DateTime endDate);
        byte[] GenerateInventoryReportPdf();
        byte[] GenerateMemberReportPdf(DateTime startDate, DateTime endDate);
    }
}