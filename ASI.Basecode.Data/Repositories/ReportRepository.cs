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

        public BorrowingKPIs GetBorrowingKPIs(DateTime startDate, DateTime endDate)
        {
            return _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => 1)
                .Select(g => new BorrowingKPIs
                {
                    TotalLoans = g.Count(),
                    ActiveLoans = g.Count(l => l.Status == Enums.LoanStatus.Active),
                    ReturnedLoans = g.Count(l => l.Status == Enums.LoanStatus.Returned),
                    OverdueLoans = g.Count(l => l.Status == Enums.LoanStatus.Overdue),
                    OnTimeReturns = g.Count(l => l.Status == Enums.LoanStatus.Returned && l.ReturnDate <= l.DueDate),
                    LateReturns = g.Count(l => l.Status == Enums.LoanStatus.Returned && l.ReturnDate > l.DueDate)
                })
                .FirstOrDefault() ?? new BorrowingKPIs();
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
            var topBookIds = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .Join(_dbContext.BookCopies,
                    loan => loan.BookCopyId,
                    copy => copy.Id,
                    (loan, copy) => copy.BookId)
                .GroupBy(bookId => bookId)
                .Select(g => new
                {
                    BookId = g.Key,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(topN)
                .ToList();

            var bookIds = topBookIds.Select(t => t.BookId).ToList();
            var books = _dbContext.Books
                .AsNoTracking()
                .Where(b => bookIds.Contains(b.Id))
                .ToDictionary(b => b.Id, b => b.Title);

            return topBookIds.Select(t => new TopBookData
            {
                Title = books.ContainsKey(t.BookId) ? books[t.BookId] : "Unknown",
                BorrowCount = t.BorrowCount
            }).ToList();
        }

        public List<TimeTrendData> GetBorrowingTrend(DateTime startDate, DateTime endDate, string timeBinning)
        {
            var dailyCounts = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => l.BorrowDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToList();

            var aggregatedData = new Dictionary<string, int>();

            if (timeBinning == "Day")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy-MM-dd"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else if (timeBinning == "Week")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.AddDays(-(int)d.Date.DayOfWeek).ToString("yyyy-MM-dd"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else if (timeBinning == "Month")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy-MM"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }

            var expectedLabels = GenerateTimeLabels(startDate, endDate, timeBinning);
            
            return expectedLabels.Select(label => new TimeTrendData 
            { 
                TimeLabel = label, 
                Count = aggregatedData.TryGetValue(label, out var count) ? count : 0 
            }).ToList();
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
                else if (s.Status == Enums.BookStatus.Borrowed) dist.Loaned += s.Count;
                else if (s.Status == Enums.BookStatus.Discontinued) dist.Lost += s.Count; // Existing DB mapping
                else if (s.Status == Enums.BookStatus.Maintenance) dist.Maintenance += s.Count;
                else if (s.Status == Enums.BookStatus.Lost) dist.Lost += s.Count;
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
            var topMemberIds = _dbContext.Loans
                .AsNoTracking()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate)
                .GroupBy(l => l.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(topN)
                .ToList();

            var userIds = topMemberIds.Select(t => t.UserId).ToList();
            var users = _dbContext.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionary(u => u.Id);

            return topMemberIds.Select(t => new TopMemberData
            {
                FullName = users.ContainsKey(t.UserId) ? users[t.UserId].FirstName + " " + users[t.UserId].LastName : "Unknown",
                BorrowCount = t.BorrowCount
            }).ToList();
        }

        public List<TimeTrendData> GetRegistrationTrend(DateTime startDate, DateTime endDate, string timeBinning)
        {
            var dailyCounts = _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role == Enums.UserRole.Member && u.CreatedAt >= startDate && u.CreatedAt <= endDate)
                .GroupBy(u => u.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToList();

            var aggregatedData = new Dictionary<string, int>();

            if (timeBinning == "Day")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy-MM-dd"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else if (timeBinning == "Week")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.AddDays(-(int)d.Date.DayOfWeek).ToString("yyyy-MM-dd"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else if (timeBinning == "Month")
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy-MM"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }
            else
            {
                aggregatedData = dailyCounts.GroupBy(d => d.Date.ToString("yyyy"))
                                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
            }

            var expectedLabels = GenerateTimeLabels(startDate, endDate, timeBinning);
            
            return expectedLabels.Select(label => new TimeTrendData 
            { 
                TimeLabel = label, 
                Count = aggregatedData.TryGetValue(label, out var count) ? count : 0 
            }).ToList();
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

        private List<string> GenerateTimeLabels(DateTime start, DateTime end, string binning)
        {
            var labels = new List<string>();
            var current = start.Date;
            var endDate = end.Date;

            if (binning == "Day")
            {
                while (current <= endDate)
                {
                    labels.Add(current.ToString("yyyy-MM-dd"));
                    current = current.AddDays(1);
                }
            }
            else if (binning == "Week")
            {
                var currentWeekStart = current.AddDays(-(int)current.DayOfWeek);
                var endWeekStart = endDate.AddDays(-(int)endDate.DayOfWeek);
                while (currentWeekStart <= endWeekStart)
                {
                    labels.Add(currentWeekStart.ToString("yyyy-MM-dd"));
                    currentWeekStart = currentWeekStart.AddDays(7);
                }
            }
            else if (binning == "Month")
            {
                var currentMonth = new DateTime(current.Year, current.Month, 1);
                var endMonth = new DateTime(endDate.Year, endDate.Month, 1);
                while (currentMonth <= endMonth)
                {
                    labels.Add(currentMonth.ToString("yyyy-MM"));
                    currentMonth = currentMonth.AddMonths(1);
                }
            }
            else // Year
            {
                var currentYear = new DateTime(current.Year, 1, 1);
                var endYear = new DateTime(endDate.Year, 1, 1);
                while (currentYear <= endYear)
                {
                    labels.Add(currentYear.ToString("yyyy"));
                    currentYear = currentYear.AddYears(1);
                }
            }

            return labels.Distinct().ToList();
        }
    }
}
