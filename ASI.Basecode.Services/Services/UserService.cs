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
                        foundUser.PasswordResetToken = Guid.NewGuid().ToString();
                        foundUser.PasswordTokenExpiry = DateTime.UtcNow.AddHours(1);
                    }
                    _repository.UpdateUser(foundUser);
                }
            }
            
            return LoginResult.Failed;
        }

        public void AddUser(UserViewModel model)
        {
            var user = new User();
            if (!_repository.UserExistsByEmail(model.Email))
            {
                _mapper.Map(model, user);
                user.PasswordHash = PasswordManager.HashPassword(model.Password);
                user.IsActive = true;
                user.IsEmailVerified = false;
                user.EmailVerificationToken = Guid.NewGuid().ToString();
                user.EmailTokenExpiry = DateTime.UtcNow.AddHours(24);
                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;

                _repository.AddUser(user);
            }
            else
            {
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }
        }
    }
}
