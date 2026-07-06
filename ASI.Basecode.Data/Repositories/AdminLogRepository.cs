using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System.Linq;

namespace ASI.Basecode.Data.Repositories
{
    public class AdminLogRepository : BaseRepository, IAdminLogRepository
    {
        public AdminLogRepository(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public IQueryable<AdminLog> GetLogs()
        {
            return this.GetDbSet<AdminLog>();
        }

        public void AddLog(AdminLog log)
        {
            this.GetDbSet<AdminLog>().Add(log);
            UnitOfWork.SaveChanges();
        }
    }
}
