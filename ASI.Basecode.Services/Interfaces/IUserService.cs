using System;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IUserService
    {
        LoginResult AuthenticateUser(string email, string password, ref User user);
        string AddUser(UserViewModel model);
        string GeneratePasswordResetToken(string email);
        string GenerateEmailVerificationToken(string email);
        bool ResetPassword(string email, string plainToken, string newPassword);
        bool VerifyEmail(string email, string plainToken);
        User GetUserById(Guid id);
        bool UpdateUserInfo(Guid id, string email, string phoneNumber, string address);
        bool ChangePassword(Guid id, string currentPassword, string newPassword);
    }
}