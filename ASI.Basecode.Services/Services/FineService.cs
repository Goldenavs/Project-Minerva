using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.Services.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ASI.Basecode.Resources.Constants.Enums;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.Configuration;

namespace ASI.Basecode.Services.Services
{
    public class FineService : IFineService
    {
        private readonly IFineRepository _fineRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public FineService(IFineRepository fineRepository, IUserRepository userRepository, IEmailService emailService, IConfiguration configuration, IMapper mapper)
        {
            _fineRepository = fineRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _configuration = configuration;
            _mapper = mapper;
        }

        public List<FineViewModel> GetFinesByUserId(Guid userId, FineStatus? status = null)
        {
            var fines = _fineRepository.GetFines()
                .IgnoreQueryFilters()
                .Include(f => f.Loan).ThenInclude(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Where(f => f.UserId == userId);

            if (status.HasValue)
            {
                fines = fines.Where(f => f.Status == status);
            }

            var finesList = fines.ToList();
            var fineViewModels = _mapper.Map<List<FineViewModel>>(finesList);

            foreach (var vm in fineViewModels)
            {
                var fine = finesList.First(f => f.Id == vm.Id);
                if (fine.Loan?.PhysicalBook?.Book != null)
                {
                    vm.BookTitle = fine.Loan.PhysicalBook.Book.Title;
                }
            }

            return fineViewModels;
        }

        public decimal GetTotalUnpaidAmount(Guid userId)
        {
            return _fineRepository.GetFines()
                .Where(f => f.UserId == userId && f.Status == FineStatus.Unpaid)
                .Sum(f => f.Amount);
        }

        public (List<FineViewModel> Fines, int TotalCount) GetFinesByUserIdPaginated(Guid userId, FineStatus status, int page, int pageSize)
        {
            var query = _fineRepository.GetFines()
                .IgnoreQueryFilters()
                .Include(f => f.Loan).ThenInclude(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Where(f => f.UserId == userId && f.Status == status);

            var totalCount = query.Count();

            var fines = query
                .OrderByDescending(f => f.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var mappedFines = _mapper.Map<List<FineViewModel>>(fines);

            foreach (var vm in mappedFines)
            {
                var fine = fines.First(f => f.Id == vm.Id);
                if (fine.Loan?.PhysicalBook?.Book != null)
                {
                    vm.BookTitle = fine.Loan.PhysicalBook.Book.Title;
                }
            }

            return (mappedFines, totalCount);
        }

        public List<FineViewModel> GetFinesByLoanId(Guid loanId)
        {
            var fines = _fineRepository.GetFinesByLoanId(loanId)
                .IgnoreQueryFilters()
                .Include(f => f.Loan).ThenInclude(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .ToList();

            var fineViewModels = _mapper.Map<List<FineViewModel>>(fines);

            foreach (var vm in fineViewModels)
            {
                var fine = fines.First(f => f.Id == vm.Id);
                if (fine.Loan?.PhysicalBook?.Book != null)
                {
                    vm.BookTitle = fine.Loan.PhysicalBook.Book.Title;
                }
            }

            return fineViewModels;
        }

        public FineViewModel GetFineDetails(Guid fineId)
        {
            var fine = _fineRepository.GetFines()
                .IgnoreQueryFilters()
                .Include(f => f.Loan).ThenInclude(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .FirstOrDefault(f => f.Id == fineId);
                
            if (fine == null)
                return null;

            var vm = _mapper.Map<FineViewModel>(fine);
            if (fine.Loan?.PhysicalBook?.Book != null)
            {
                vm.BookTitle = fine.Loan.PhysicalBook.Book.Title;
            }
            return vm;
        }

        public void CreateFine(FineViewModel model)
        {
            var fine = new Fine
            {
                Id = Guid.NewGuid(),
                UserId = model.UserId,
                LoanId = model.LoanId,
                Amount = model.Amount,
                FineType = model.FineType,
                Status = model.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _fineRepository.AddFine(fine);
        }

        public void UpdateFine(FineViewModel model)
        {
            var fine = _fineRepository.GetFines()
                .IgnoreQueryFilters()
                .FirstOrDefault(f => f.Id == model.Id);

            if (fine == null)
                return;

            fine.UserId = model.UserId;
            fine.LoanId = model.LoanId;
            fine.Amount = model.Amount;
            fine.FineType = model.FineType;
            fine.Status = model.Status;
            fine.PaidAt = model.PaidAt;
            fine.UpdatedAt = DateTime.UtcNow;

            _fineRepository.UpdateFine(fine);
        }

        public async Task<ClearFinesResult> ClearFines(Guid userId)
        {
            var fines = _fineRepository.GetFines()
                .Include(f => f.Loan).ThenInclude(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Where(f => f.UserId == userId && f.Status == FineStatus.Unpaid)
                .ToList();

            var totalAmount = fines.Sum(f => f.Amount);

            foreach (var fine in fines)
            {
                fine.Status = FineStatus.Paid;
                fine.PaidAt = DateTime.UtcNow;
            }

            if (fines.Any())
            {
                _fineRepository.UpdateFines(fines);
            }

            var user = _userRepository.GetUserById(userId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                var details = new Dictionary<string, string>
                {
                    { "Total Amount Cleared", $"{currencySymbol}{totalAmount:N2}" },
                    { "Number of Fines Settled", fines.Count.ToString() },
                    { "Date Cleared", DateTime.UtcNow.ToString("MMMM dd, yyyy") },
                    { "Account Status", "Active — Borrowing Restored" }
                };

                var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                    "Fines Cleared — Account Reactivated",
                    "All your outstanding fines have been successfully settled. Your borrowing privileges have been fully restored — you can now borrow books again. This email serves as your receipt.",
                    details
                );

                await _emailService.SendEmailAsync(user.Email, "Fines Cleared & Account Reactivated — Project Minerva", emailBody);
            }

            return new ClearFinesResult
            {
                Success = true,
                UserId = user?.Id ?? userId,
                UserFullName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User"
            };
        }
    }
}
