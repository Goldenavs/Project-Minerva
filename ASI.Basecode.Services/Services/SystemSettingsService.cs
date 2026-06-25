using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class SystemSettingsService : ISystemSettingsService
    {
        private readonly ISystemSettingsRepository _systemSettingsRepository;

        public SystemSettingsService(ISystemSettingsRepository systemSettingsRepository)
        {
            _systemSettingsRepository = systemSettingsRepository;
        }

        public SystemSettingsViewModel GetSystemSettings()
        {
            return _systemSettingsRepository.GetSystemSettings().Select(x => new SystemSettingsViewModel
            {
                Id = x.Id,
                BaseFineAmount = x.BaseFineAmount,
                DailyOverdueRate = x.DailyOverdueRate,
                MaxLoanLimit = x.MaxLoanLimit,
                StandardLoanDays = x.StandardLoanDays,
                MaxRenewals = x.MaxRenewals 
            }).FirstOrDefault();
        }

        public void UpdateSystemSetting(SystemSettingsViewModel systemSetting)
        {
            var systemSettingEntity = _systemSettingsRepository.GetSystemSettings().FirstOrDefault();
            if (systemSettingEntity != null)
            {
                systemSettingEntity.BaseFineAmount = systemSetting.BaseFineAmount;
                systemSettingEntity.DailyOverdueRate = systemSetting.DailyOverdueRate;
                systemSettingEntity.MaxLoanLimit = systemSetting.MaxLoanLimit;
                systemSettingEntity.StandardLoanDays = systemSetting.StandardLoanDays;
                systemSettingEntity.MaxRenewals = systemSetting.MaxRenewals;    
                _systemSettingsRepository.UpdateSystemSetting(systemSettingEntity);
            }
        }
    }
}