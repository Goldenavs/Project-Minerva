using ASI.Basecode.Data.Models;
using System.Linq;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IAdminLogRepository
    {
        IQueryable<AdminLog> GetLogs();
        void AddLog(AdminLog log);
    }
}
