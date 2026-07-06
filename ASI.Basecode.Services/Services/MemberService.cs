using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class MemberService : IMemberService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IFineRepository _fineRepository;
        private readonly IUserService _userService; // Injected to handle password logic

        public MemberService(IUserRepository userRepo, ILoanRepository loanRepo, IFineRepository fineRepo, IUserService userService)
        {
            _userRepository = userRepo;
            _loanRepository = loanRepo;
            _fineRepository = fineRepo;
            _userService = userService;
        }

        public MemberProfileViewModel GetMemberProfile(string userId)
        {
            Guid userGuid = Guid.Parse(userId);

            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userGuid);
            if (user == null) return null;

            var activeLoans = _loanRepository.GetLoansByUserId(userGuid)
                                             .Where(l => l.Status == Resources.Constants.Enums.LoanStatus.Active);

            var fines = _fineRepository.GetFines()
                .IgnoreQueryFilters()
                .Where(f => f.UserId == userGuid)
                .Include(f => f.Loan)
                    .ThenInclude(l => l.PhysicalBook)
                        .ThenInclude(bc => bc.Book)
                .ToList();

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

        // Implementation of the new interface method
        public (bool Success, string Message) UpdatePassword(string userId, ChangePasswordModel model)
        {
            Guid userGuid = Guid.Parse(userId);

            // Calling your existing IUserService logic
            bool success = _userService.ChangePassword(userGuid, model.CurrentPassword, model.NewPassword);

            if (success)
            {
                return (true, "Password updated successfully.");
            }

            return (false, "Failed to update password. Please verify your current password.");
        }

        public (bool Success, string Message) UpdateProfile(
     string userId,
     UserViewModel model)
        {
            try
            {
                Guid userGuid = Guid.Parse(userId);

                var user = _userRepository
                    .GetUsers()
                    .FirstOrDefault(u => u.Id == userGuid);

                if (user == null)
                {
                    return (false, "User not found.");
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;
                user.Address = model.Address;

                _userRepository.UpdateUser(user);

                return (true, "Profile updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}