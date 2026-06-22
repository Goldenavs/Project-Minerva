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

        public LoginResult AuthenticateUser(string email, string password, ref User user)
        {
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
                        // For auto lockout token, you could generate one here, but we will let them use Forgot Password
                    }
                    _repository.UpdateUser(foundUser);
                }
            }

            return LoginResult.Failed;
        }

        public string AddUser(UserViewModel model)
        {
            var user = new User();
            if (!_repository.UserExistsByEmail(model.Email))
            {
                _mapper.Map(model, user);
                user.PasswordHash = PasswordManager.HashPassword(model.Password);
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

        public string GeneratePasswordResetToken(string email)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Email == email);
            if (user != null)
            {
                var plainToken = TokenManager.GenerateSecureToken();
                user.PasswordResetToken = TokenManager.HashTokenWithSHA256(plainToken);
                user.PasswordTokenExpiry = DateTime.UtcNow.AddHours(1);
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
                    user.IsActive = true; // Unlock account if it was locked out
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

        public User GetUserById(Guid id)
        {
            return _repository.GetUsers().FirstOrDefault(x => x.Id == id);
        }

        public bool UpdateUserInfo(Guid id, string email, string phoneNumber, string address)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Id == id);
            if (user == null)
            {
                return false;
            }

            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
                && _repository.UserExistsByEmail(email))
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            user.Email = email;
            user.PhoneNumber = phoneNumber;
            user.Address = address;
            user.UpdatedAt = DateTime.UtcNow;
            _repository.UpdateUser(user);
            return true;
        }

        public bool ChangePassword(Guid id, string currentPassword, string newPassword)
        {
            var user = _repository.GetUsers().FirstOrDefault(x => x.Id == id);
            if (user == null || !PasswordManager.VerifyPassword(currentPassword, user.PasswordHash))
            {
                return false;
            }

            user.PasswordHash = PasswordManager.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            _repository.UpdateUser(user);
            return true;
        }
    }
}