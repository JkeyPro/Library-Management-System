using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface ISettingsRepository
    {
        List<SystemSetting> GetAll();
        SystemSetting GetByKey(string settingKey);
        void Update(SystemSetting setting, int updatedByUserId);
        void UpdateSettings(IList<SystemSetting> settings, int updatedByUserId);
    }
}
