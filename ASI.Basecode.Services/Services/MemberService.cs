using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models;
using Microsoft.EntityFrameworkCore; // Required for .Include()
using System;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class MemberService : IMemberService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IFineRepository _fineRepository;

        public MemberService(IUserRepository userRepo, ILoanRepository loanRepo, IFineRepository fineRepo)
        {
            _userRepository = userRepo;
            _loanRepository = loanRepo;
            _fineRepository = fineRepo;
        }

        public MemberProfileViewModel GetMemberProfile(string userId)
        {
            Guid userGuid = Guid.Parse(userId); // Ensure correct type conversion

            // 1. Fetch User
            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userGuid);
            if (user == null) return null;

            // 2. Fetch Loans (Active only)
            var activeLoans = _loanRepository.GetLoansByUserId(userGuid)
                                             .Where(l => l.Status == Resources.Constants.Enums.LoanStatus.Active);

            // 3. Fetch Fines with Eager Loading (Navigating the ERD relationships)
            var fines = _fineRepository.GetFines()
                .Where(f => f.UserId == userGuid)
                .Include(f => f.Loan)
                    .ThenInclude(l => l.PhysicalBook)
                        .ThenInclude(bc => bc.Book)
                .ToList();

            // 4. Map to ViewModel
            return new MemberProfileViewModel
            {
                User = new UserViewModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                    CreatedTime = user.CreatedAt,
                    IsActive = user.IsActive
                },
                Fines = fines.Select(f => new FineViewModel
                {
                    BookTitle = f.Loan?.PhysicalBook?.Book?.Title ?? "Unknown Title",
                    Amount = f.Amount,
                    FineType = f.FineType,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt
                }).ToList(),
                ActiveLoanCount = activeLoans.Count()
            };
        }
    }
}