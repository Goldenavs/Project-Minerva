using System;
using System.Linq;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.Services.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;

        public ReportService(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public BorrowingReportViewModel GetBorrowingReportData(DateTime startDate, DateTime endDate)
        {
            var returnStats = _reportRepository.GetLoanReturnStats(startDate, endDate);
            int totalLoans = _reportRepository.GetTotalLoans(startDate, endDate);
            
            double onTimeRate = totalLoans > 0 ? (double)returnStats.OnTime / totalLoans * 100 : 0;
            double overdueRate = totalLoans > 0 ? (double)returnStats.Overdue / totalLoans * 100 : 0;

            // Determine binning based on date range difference
            var daysDiff = (endDate - startDate).TotalDays;
            string binning = "Month";
            if (daysDiff <= 14) binning = "Day";
            else if (daysDiff <= 90) binning = "Week";
            else if (daysDiff > 730) binning = "Year";

            var dataLoanDist = _reportRepository.GetLoanStatusDistribution(startDate, endDate);

            return new BorrowingReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalLoans = totalLoans,
                OnTimeReturnRate = Math.Round(onTimeRate, 2),
                OverdueRate = Math.Round(overdueRate, 2),
                FinesCollected = _reportRepository.GetFinesCollected(startDate, endDate),
                TopBorrowedBooks = _reportRepository.GetTopBorrowedBooks(startDate, endDate, 10)
                    .Select(x => new TopBookData { Title = x.Title, BorrowCount = x.BorrowCount }).ToList(),
                LoanStatusDistribution = new LoanStatusDistribution { Active = dataLoanDist.Active, Returned = dataLoanDist.Returned, Overdue = dataLoanDist.Overdue },
                BorrowingTrend = _reportRepository.GetBorrowingTrend(startDate, endDate, binning)
                    .Select(x => new TimeTrendData { Label = x.TimeLabel, Count = x.Count }).ToList(),
                RecentOverdueLoans = _reportRepository.GetRecentOverdueLoans(startDate, endDate, 5)
            };
        }

        public InventoryReportViewModel GetInventoryReportData()
        {
            var dataDist = _reportRepository.GetCopyStatusDistribution();

            return new InventoryReportViewModel
            {
                GeneratedAt = DateTime.UtcNow,
                UniqueTitles = _reportRepository.GetUniqueTitlesCount(),
                PhysicalCopies = _reportRepository.GetPhysicalCopiesCount(),
                AvailabilityRate = CalculateAvailabilityRate(),
                AverageReplacementPrice = _reportRepository.GetAverageReplacementPrice(),
                StatusDistribution = new CopyStatusDistribution { Available = dataDist.Available, AllBorrowed = dataDist.Loaned, Discontinued = dataDist.Lost },
                BooksPerGenre = _reportRepository.GetBooksPerGenre()
                    .Select(x => new GenreCountData { Genre = x.GenreName, TitleCount = x.BookCount }).ToList(),
                DiscontinuedCopies = _reportRepository.GetDiscontinuedCopies()
                    .Select(x => new DiscontinuedCopyItem { Title = x.Title, AccessionNumber = x.Barcode, ConditionRemarks = x.Notes }).ToList(),
                RecentAdditions = _reportRepository.GetNewlyCatalogedBooks(5)
            };
        }

        private double CalculateAvailabilityRate()
        {
            var dist = _reportRepository.GetCopyStatusDistribution();
            int total = dist.Available + dist.Loaned + dist.Maintenance + dist.Lost;
            if (total == 0) return 0;
            return Math.Round((double)dist.Available / total * 100, 2);
        }

        public MemberReportViewModel GetMemberReportData(DateTime startDate, DateTime endDate)
        {
            var statusDist = _reportRepository.GetMemberStatusDistribution();
            
            var daysDiff = (endDate - startDate).TotalDays;
            string binning = "Month";
            if (daysDiff <= 14) binning = "Day";
            else if (daysDiff <= 90) binning = "Week";
            else if (daysDiff > 730) binning = "Year";

            return new MemberReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalMembers = statusDist.Active + statusDist.Suspended,
                ActiveMembers = statusDist.Active,
                SuspendedMembers = statusDist.Suspended,
                NewRegistrations = _reportRepository.GetNewRegistrations(startDate, endDate),
                TopBorrowers = _reportRepository.GetTopBorrowers(startDate, endDate, 10)
                    .Select(x => new TopMemberData { MemberName = x.FullName, TotalLoans = x.BorrowCount }).ToList(),
                RegistrationTrend = _reportRepository.GetRegistrationTrend(startDate, endDate, binning)
                    .Select(x => new TimeTrendData { Label = x.TimeLabel, Count = x.Count }).ToList(),
                TopUnpaidFines = _reportRepository.GetTopUnpaidFines(10)
                    .Select(x => new TopFinesData { MemberName = x.FullName, UnpaidAmount = x.UnpaidAmount }).ToList(),
                RecentSuspensions = _reportRepository.GetRecentSuspensions(startDate, endDate, 5)
            };
        }

        public byte[] GenerateBorrowingReportPdf(DateTime startDate, DateTime endDate)
        {
            // TODO: Implement PDF generation using QuestPDF and ScottPlot
            return Array.Empty<byte>();
        }

        public byte[] GenerateInventoryReportPdf()
        {
            // TODO: Implement PDF generation using QuestPDF and ScottPlot
            return Array.Empty<byte>();
        }

        public byte[] GenerateMemberReportPdf(DateTime startDate, DateTime endDate)
        {
            // TODO: Implement PDF generation using QuestPDF and ScottPlot
            return Array.Empty<byte>();
        }
    }
}