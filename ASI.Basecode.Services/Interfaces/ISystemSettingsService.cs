using System;
using ASI.Basecode.Data.Models;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.Services.Interfaces
{
    public interface ISystemSettingsService
    {
        SystemSettingsViewModel GetSystemSettings();
        void UpdateSystemSetting(SystemSettingsViewModel systemSetting);
    }
}