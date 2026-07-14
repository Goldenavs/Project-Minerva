using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Manager;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using System;
using System.IO;
using System.Linq;
using static ASI.Basecode.Resources.Constants.Enums;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ASI.Basecode.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public LoginResult AuthenticateUser(string email, string password, ref User user, out int remainingAttempts)
        {
            remainingAttempts = 0;
            user = new User();
            var foundUser = _repository.GetUsers().FirstOrDefault(x => x.Email == email);

            if (foundUser != null)
            {
                if (!foundUser.IsActive)
                {
                    return LoginResult.LockedOut;
                }

                if (!foundUser.IsEmailVerified)
                {
                    return LoginResult.EmailNotVerified;
                }

                if (PasswordManager.VerifyPassword(password, foundUser.PasswordHash))
                {
                    foundUser.FailedLoginCount = 0;
                    foundUser.LastLoginAt = DateTime.UtcNow;
                    _repository.UpdateUser(foundUser);

                    user = foundUser;
                    return LoginResult.Success;
                }
                else
                {
                    foundUser.FailedLoginCount++;
                    if (foundUser.FailedLoginCount >= 5)
                    {
                        foundUser.IsActive = false;
                        _repository.UpdateUser(foundUser);
                        return LoginResult.LockedOut;
                    }
                    remainingAttempts = 5 - foundUser.FailedLoginCount;
                    _repository.UpdateUser(foundUser);
                }
            }

            return LoginResult.Failed;
        }

        public string AddUser(User user, string password)
        {
            if (!_repository.UserExistsByEmail(user.Email))
            {
                user.PasswordHash = PasswordManager.HashPassword(password);
                user.IsActive = true;
                user.IsEmailVerified = false;

                var plainToken = TokenManager.GenerateSecureToken();
                user.EmailVerificationToken = TokenManager.HashTokenWithSHA256(plainToken);
                user.EmailTokenExpiry = DateTime.UtcNow.AddHours(24);

                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;

                _repository.AddUser(user);

                return plainToken;
            }
            else
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }
        }

        private static readonly TimeSpan PasswordResetTokenLifetime = TimeSpan.FromHours(1);
        private static readonly TimeSpan PasswordResetCooldown = TimeSpan.FromMinutes(2);

        public string GeneratePasswordResetToken(string email)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Email == email);
            if (user != null)
            {
                // Infer when the last token was issued: expiry - lifetime.
                // Block re-requests within the cooldown window (no new DB column needed).
                if (user.PasswordTokenExpiry.HasValue)
                {
                    var issuedAt = user.PasswordTokenExpiry.Value - PasswordResetTokenLifetime;
                    if (DateTime.UtcNow - issuedAt < PasswordResetCooldown)
                    {
                        var secondsLeft = (int)(PasswordResetCooldown - (DateTime.UtcNow - issuedAt)).TotalSeconds;
                        throw new InvalidOperationException($"COOLDOWN:{secondsLeft}");
                    }
                }

                var plainToken = TokenManager.GenerateSecureToken();
                user.PasswordResetToken = TokenManager.HashTokenWithSHA256(plainToken);
                user.PasswordTokenExpiry = DateTime.UtcNow.Add(PasswordResetTokenLifetime);
                _repository.UpdateUser(user);
                return plainToken;
            }
            return null;
        }

        public string GenerateEmailVerificationToken(string email)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Email == email);
            if (user != null && !user.IsEmailVerified)
            {
                var plainToken = TokenManager.GenerateSecureToken();
                user.EmailVerificationToken = TokenManager.HashTokenWithSHA256(plainToken);
                user.EmailTokenExpiry = DateTime.UtcNow.AddHours(24);
                _repository.UpdateUser(user);
                return plainToken;
            }
            return null;
        }

        public bool ResetPassword(string email, string plainToken, string newPassword)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Email == email);
            if (user != null && !string.IsNullOrEmpty(user.PasswordResetToken) && user.PasswordTokenExpiry > DateTime.UtcNow)
            {
                var hashedToken = TokenManager.HashTokenWithSHA256(plainToken);
                if (user.PasswordResetToken == hashedToken)
                {
                    user.PasswordHash = PasswordManager.HashPassword(newPassword);
                    user.PasswordResetToken = null;
                    user.PasswordTokenExpiry = null;
                    user.FailedLoginCount = 0;
                    user.IsActive = true;
                    _repository.UpdateUser(user);
                    return true;
                }
            }
            return false;
        }

        public bool VerifyEmail(string email, string plainToken)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Email == email);
            if (user != null && !user.IsEmailVerified && !string.IsNullOrEmpty(user.EmailVerificationToken) && user.EmailTokenExpiry > DateTime.UtcNow)
            {
                var hashedToken = TokenManager.HashTokenWithSHA256(plainToken);
                if (user.EmailVerificationToken == hashedToken)
                {
                    user.IsEmailVerified = true;
                    user.EmailVerificationToken = null;
                    user.EmailTokenExpiry = null;
                    _repository.UpdateUser(user);
                    return true;
                }
            }
            return false;
        }

        public (IEnumerable<MemberSummaryItem> Data, int TotalPages, int TotalCount) GetMembers(string search, string statusFilter, int page, int pageSize = 10)
        {
            var query = _repository.GetUsers()
                .AsNoTracking()
                .Where(u => u.Role == UserRole.Member);

            // Search — no .ToLower() needed, SQL Server collation is case-insensitive
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).Contains(search)
                    || u.Email.Contains(search));
            }

            // Status filter
            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(u => u.IsActive && u.IsEmailVerified);
                else if (statusFilter.Equals("Inactive", StringComparison.OrdinalIgnoreCase)
                      || statusFilter.Equals("Suspended", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(u => !u.IsActive);
                else if (statusFilter.Equals("Unverified", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(u => u.IsActive && !u.IsEmailVerified);
            }

            // Count on the lightweight query — no JOINs
            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Project directly into DTO — aggregation becomes SQL subqueries
            var memberSummaries = query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new MemberSummaryItem
                {
                    UserId = u.Id,
                    Name = u.FirstName + " " + u.LastName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    ActiveLoansCount = u.LoanHistory.Count(l => l.Status == LoanStatus.Active),
                    TotalUnpaidFines = u.Fines
                        .Where(f => f.Status == FineStatus.Unpaid)
                        .Sum(f => f.Amount),
                    IsActive = u.IsActive,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedTime = u.CreatedAt
                })
                .ToList();

            return (memberSummaries, totalPages, totalCount);
        }

        public int GetActiveMemberCount()
        {
            return _repository.GetUsers().Count(u => u.Role == UserRole.Member && u.IsActive && u.IsEmailVerified);
        }

        public (int TotalMembers, int TotalSuspended, int TotalUnverified) GetMemberStatistics()
        {
            var stats = _repository.GetUsers()
                .Where(u => u.Role == UserRole.Member)
                .GroupBy(u => 1)
                .Select(g => new
                {
                    TotalMembers = g.Count(),
                    TotalSuspended = g.Count(u => !u.IsActive),
                    TotalUnverified = g.Count(u => u.IsActive && !u.IsEmailVerified)
                })
                .FirstOrDefault();

            return stats != null 
                ? (stats.TotalMembers, stats.TotalSuspended, stats.TotalUnverified) 
                : (0, 0, 0);
        }


        public User GetUserById(Guid userId)
        {
            return _repository.GetUsers().FirstOrDefault(u => u.Id == userId);
        }

        public bool ChangePassword(Guid userId, string currentPassword, string newPassword)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                if (PasswordManager.VerifyPassword(currentPassword, user.PasswordHash))
                {
                    user.PasswordHash = PasswordManager.HashPassword(newPassword);
                    user.UpdatedAt = DateTime.UtcNow;
                    _repository.UpdateUser(user);
                    return true;
                }
            }
            return false;
        }

        public bool UpdateUserProfile(Guid userId, UserViewModel model)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;
                user.Address = model.Address;
                user.UpdatedAt = DateTime.UtcNow;

                _repository.UpdateUser(user);
                return true;
            }
            return false;
        }
    }
}