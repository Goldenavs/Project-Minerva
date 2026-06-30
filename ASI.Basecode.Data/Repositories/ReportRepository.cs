using System;
using System.Collections.Generic;
using System.Linq;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Resources.Constants;
using Microsoft.EntityFrameworkCore;

namespace ASI.Basecode.Data.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly AsiBasecodeDBContext _dbContext;

        public ReportRepository(AsiBasecodeDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int GetTotalLoans(DateTime startDate, DateTime endDate)
        {
            return _dbContext.Loans
                .AsNoTracking()
                .Count(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate);
        }

        public (int OnTime, int Overdue) GetLoanReturnStats(DateTime startDate, DateTime endDate)
        {
            var loans = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate && l.Status == Enums.LoanStatus.Returned)
                .Select(l => new { l.ReturnDate, l.DueDate })
                .ToList();

            int onTime = loans.Count(l => l.ReturnDate <= l.DueDate);
            int overdue = loans.Count(l => l.ReturnDate > l.DueDate);

            return (onTime, overdue);
        }

        public decimal GetFinesCollected(DateTime startDate, DateTime endDate)
        {
            return _dbContext.Fines
                .AsNoTracking()
                .Where(f => f.PaidAt >= startDate && f.PaidAt <= endDate && f.Status == Enums.FineStatus.Paid)
                .Sum(f => f.Amount);
        }

        public List<TopBookData> GetTopBorrowedBooks(DateTime startDate, DateTime endDate, int topN)
        {
            return _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => l.PhysicalBook.Book.Title)
                .Select(g => new TopBookData
                {
                    Title = g.Key,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(topN)
                .ToList();
        }

        public LoanStatusDistribution GetLoanStatusDistribution(DateTime startDate, DateTime endDate)
        {
            var statuses = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => l.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var dist = new LoanStatusDistribution();
            foreach (var s in statuses)
            {
                if (s.Status == Enums.LoanStatus.Active) dist.Active = s.Count;
                else if (s.Status == Enums.LoanStatus.Returned) dist.Returned = s.Count;
                else if (s.Status == Enums.LoanStatus.Overdue) dist.Overdue = s.Count;
            }
            return dist;
        }

        public List<TimeTrendData> GetBorrowingTrend(DateTime startDate, DateTime endDate, string timeBinning)
        {
            var loans = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .Select(l => l.BorrowDate)
                .ToList();

            // Client-side grouping based on timeBinning
            if (timeBinning == "Day")
            {
                return loans.GroupBy(d => d.ToString("yyyy-MM-dd"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else if (timeBinning == "Week")
            {
                // Simple week grouping (ISO 8601 can be complex, using start of week logic)
                return loans.GroupBy(d => d.AddDays(-(int)d.DayOfWeek).ToString("yyyy-MM-dd"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else if (timeBinning == "Month")
            {
                return loans.GroupBy(d => d.ToString("yyyy-MM"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else // Year
            {
                return loans.GroupBy(d => d.ToString("yyyy"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
        }

        public int GetUniqueTitlesCount()
        {
            return _dbContext.Books.AsNoTracking().Count(b => !b.IsDeleted);
        }

        public int GetPhysicalCopiesCount()
        {
            return _dbContext.BookCopies.AsNoTracking().Count(bc => !bc.IsDeleted);
        }

        public decimal GetAverageReplacementPrice()
        {
            var prices = _dbContext.Books.AsNoTracking().Where(b => !b.IsDeleted).Select(b => b.ReplacementPrice).ToList();
            if (prices.Any()) return prices.Average();
            return 0;
        }

        public CopyStatusDistribution GetCopyStatusDistribution()
        {
            var statuses = _dbContext.BookCopies
                .AsNoTracking()
                .Where(bc => !bc.IsDeleted)
                .GroupBy(bc => bc.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var dist = new CopyStatusDistribution();
            foreach (var s in statuses)
            {
                if (s.Status == Enums.BookStatus.Available) dist.Available += s.Count;
                else if (s.Status == Enums.BookStatus.Unavailable) dist.Loaned += s.Count; // Assuming Unavailable means loaned or maintenance
                else if (s.Status == Enums.BookStatus.Discontinued) dist.Lost += s.Count; // Assuming Discontinued means lost/withdrawn
            }
            return dist;
        }

        public List<GenreCountData> GetBooksPerGenre()
        {
            var genreCounts = _dbContext.Books
                .AsNoTracking()
                .Where(b => !b.IsDeleted)
                .GroupBy(b => b.Genre.Name)
                .Select(g => new GenreCountData { GenreName = g.Key, BookCount = g.Count() })
                .OrderByDescending(g => g.BookCount)
                .ToList();

            if (genreCounts.Count > 10)
            {
                var top10 = genreCounts.Take(10).ToList();
                var othersCount = genreCounts.Skip(10).Sum(g => g.BookCount);
                top10.Add(new GenreCountData { GenreName = "Others", BookCount = othersCount });
                return top10;
            }

            return genreCounts;
        }

        public List<DiscontinuedCopyItem> GetDiscontinuedCopies()
        {
            return _dbContext.BookCopies
                .AsNoTracking()
                .Where(bc => bc.Status == Enums.BookStatus.Discontinued)
                .Select(bc => new DiscontinuedCopyItem
                {
                    Title = bc.Book.Title,
                    Barcode = bc.AccessionNumber,
                    Notes = bc.ConditionRemarks
                })
                .ToList();
        }

        public (int Active, int Suspended) GetMemberStatusDistribution()
        {
            var members = _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role == Enums.UserRole.Member)
                .GroupBy(u => u.IsActive)
                .Select(g => new { IsActive = g.Key, Count = g.Count() })
                .ToList();

            int active = members.FirstOrDefault(m => m.IsActive)?.Count ?? 0;
            int suspended = members.FirstOrDefault(m => !m.IsActive)?.Count ?? 0;

            return (active, suspended);
        }

        public int GetNewRegistrations(DateTime startDate, DateTime endDate)
        {
            return _dbContext.Users
                .AsNoTracking()
                .Count(u => u.Role == Enums.UserRole.Member && u.CreatedAt >= startDate && u.CreatedAt <= endDate);
        }

        public List<TopMemberData> GetTopBorrowers(DateTime startDate, DateTime endDate, int topN)
        {
            return _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => l.Student)
                .Select(g => new TopMemberData
                {
                    FullName = g.Key.FirstName + " " + g.Key.LastName,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(topN)
                .ToList();
        }

        public List<TimeTrendData> GetRegistrationTrend(DateTime startDate, DateTime endDate, string timeBinning)
        {
            var registrations = _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role == Enums.UserRole.Member && u.CreatedAt >= startDate && u.CreatedAt <= endDate)
                .Select(u => u.CreatedAt)
                .ToList();

            if (timeBinning == "Day")
            {
                return registrations.GroupBy(d => d.ToString("yyyy-MM-dd"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else if (timeBinning == "Week")
            {
                return registrations.GroupBy(d => d.AddDays(-(int)d.DayOfWeek).ToString("yyyy-MM-dd"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else if (timeBinning == "Month")
            {
                return registrations.GroupBy(d => d.ToString("yyyy-MM"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
            else
            {
                return registrations.GroupBy(d => d.ToString("yyyy"))
                            .Select(g => new TimeTrendData { TimeLabel = g.Key, Count = g.Count() })
                            .OrderBy(x => x.TimeLabel).ToList();
            }
        }

        public List<TopFinesData> GetTopUnpaidFines(int topN)
        {
            return _dbContext.Fines
                .AsNoTracking()
                .Where(f => f.Status == Enums.FineStatus.Unpaid)
                .GroupBy(f => f.Student)
                .Select(g => new TopFinesData
                {
                    FullName = g.Key.FirstName + " " + g.Key.LastName,
                    UnpaidAmount = g.Sum(f => f.Amount)
                })
                .OrderByDescending(x => x.UnpaidAmount)
                .Take(topN)
                .ToList();
        }
        public List<RecentOverdueLoanData> GetRecentOverdueLoans(DateTime startDate, DateTime endDate, int limit = 5)
        {
            var now = DateTime.Now;
            var loans = _dbContext.Loans
                .Include(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Include(l => l.Student)
                .AsNoTracking()
                .Where(l => (l.Status == Enums.LoanStatus.Overdue || (l.DueDate < now && l.ReturnDate == null)))
                .OrderByDescending(l => l.DueDate)
                .Take(limit)
                .ToList();

            return loans.Select(l => new RecentOverdueLoanData
            {
                Title = l.PhysicalBook.Book.Title,
                BorrowerName = l.Student.FirstName + " " + l.Student.LastName,
                DaysOverdue = (int)(now - l.DueDate).TotalDays
            }).ToList();
        }

        public List<RecentAdditionData> GetNewlyCatalogedBooks(int limit = 5)
        {
            return _dbContext.Books
                .AsNoTracking()
                .Where(b => !b.IsDeleted)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new RecentAdditionData
                {
                    Title = b.Title,
                    DateAdded = b.CreatedAt
                })
                .Take(limit)
                .ToList();
        }

        public List<RecentSuspensionData> GetRecentSuspensions(DateTime startDate, DateTime endDate, int limit = 5)
        {
            return _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role == Enums.UserRole.Member && !u.IsActive)
                .OrderByDescending(u => u.UpdatedAt)
                .Select(u => new RecentSuspensionData
                {
                    MemberName = u.FirstName + " " + u.LastName,
                    Reason = "Account Suspended"
                })
                .Take(limit)
                .ToList();
        }
    }
}
