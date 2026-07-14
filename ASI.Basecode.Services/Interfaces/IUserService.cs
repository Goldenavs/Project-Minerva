using System;
using System.Collections.Generic;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IUserService
    {
        LoginResult AuthenticateUser(string email, string password, ref User user, out int remainingAttempts);
        string AddUser(User user, string password);
        string GeneratePasswordResetToken(string email);
        string GenerateEmailVerificationToken(string email);
        bool ResetPassword(string email, string plainToken, string newPassword);
        bool VerifyEmail(string email, string plainToken);

        (IEnumerable<MemberSummaryItem> Data, int TotalPages, int TotalCount) GetMembers(string search, string statusFilter, int page, int pageSize = 10);
        int GetActiveMemberCount();
        (int TotalMembers, int TotalSuspended, int TotalUnverified) GetMemberStatistics();
        User GetUserById(Guid userId);
        bool ChangePassword(Guid userId, string currentPassword, string newPassword);
        bool UpdateUserProfile(Guid userId, UserViewModel model);
    }
}