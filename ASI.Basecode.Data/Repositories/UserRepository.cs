using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Repositories
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }
        public IQueryable<User> GetUsers()
        {
            return this.GetDbSet<User>();
        }

        public User GetUserById(Guid Id)
        {
            return this.GetDbSet<User>().FirstOrDefault(u => u.Id == Id);
        }

        public bool UserExists(Guid Id)
        {
            return this.GetDbSet<User>().Any(x => x.Id == Id);
        }

        public bool UserExistsByEmail(string email)
        {
            return this.GetDbSet<User>().Any(x => x.Email == email);
        }

        public void AddUser(User user)
        {
            this.GetDbSet<User>().Add(user);
            UnitOfWork.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            this.GetDbSet<User>().Update(user);
            UnitOfWork.SaveChanges();
        }

    }
}
