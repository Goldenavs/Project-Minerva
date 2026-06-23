using System;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IUserService
    {
        LoginResult AuthenticateUser(string email, string password, ref User user);
        string AddUser(User user, string password);
        string GeneratePasswordResetToken(string email);
        string GenerateEmailVerificationToken(string email);
        bool ResetPassword(string email, string plainToken, string newPassword);
        bool VerifyEmail(string email, string plainToken);
    }
}
