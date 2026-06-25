using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basecode.Data.Repositories;
using ASI.Basecode.Data.Interfaces;

namespace ASI.Basecode.Data.Repositories
{
    public class SystemSettingsRepository : BaseRepository, ISystemSettingsRepository
    {
        public SystemSettingsRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<SystemSettings> GetSystemSettings()
        {
            return this.GetDbSet<SystemSettings>();
        }

        public void UpdateSystemSetting(SystemSettings systemSetting)
        {
            this.GetDbSet<SystemSettings>().Update(systemSetting);
            this.UnitOfWork.SaveChanges();
        }
    }
}