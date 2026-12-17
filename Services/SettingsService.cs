using System;
using System.Collections.Generic;
using System.Globalization;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class SettingsService
    {
        public const string LibraryNameKey = "library_name";
        public const string DefaultLoanPeriodKey = "default_loan_period_days";
        public const string DailyOverduePenaltyRateKey = "daily_overdue_penalty_rate";
        private readonly ISettingsRepository repository;

        public SettingsService(ISettingsRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public List<SystemSetting> GetAll()
        {
            return repository.GetAll();
        }

        public SystemSetting GetByKey(string settingKey)
        {
            if (string.IsNullOrWhiteSpace(settingKey)) throw new ArgumentException("A setting key is required.");
            return repository.GetByKey(settingKey.Trim());
        }

        public void Update(string settingKey, string settingValue)
        {
            AuthorizationGuard.Require("SETTINGS_MANAGE");
            int userId = RequireAuthenticatedUser();
            SystemSetting setting = GetExistingSetting(settingKey);
            setting.SettingValue = ValidateValue(setting, settingValue);
            repository.Update(setting, userId);
        }

        public void UpdateSettings(string libraryName, string defaultLoanPeriod)
        {
            UpdateSettings(libraryName, defaultLoanPeriod, null);
        }

        public void UpdateSettings(string libraryName, string defaultLoanPeriod, string dailyOverduePenaltyRate)
        {
            AuthorizationGuard.Require("SETTINGS_MANAGE");
            int userId = RequireAuthenticatedUser();
            SystemSetting librarySetting = GetExistingSetting(LibraryNameKey);
            SystemSetting loanSetting = GetExistingSetting(DefaultLoanPeriodKey);
            librarySetting.SettingValue = ValidateValue(librarySetting, libraryName);
            loanSetting.SettingValue = ValidateValue(loanSetting, defaultLoanPeriod);
            List<SystemSetting> settings = new List<SystemSetting> { librarySetting, loanSetting };
            if (dailyOverduePenaltyRate != null)
            {
                SystemSetting rateSetting = GetExistingSetting(DailyOverduePenaltyRateKey);
                rateSetting.SettingValue = ValidateValue(rateSetting, dailyOverduePenaltyRate);
                settings.Add(rateSetting);
            }
            repository.UpdateSettings(settings, userId);
        }

        private SystemSetting GetExistingSetting(string settingKey)
        {
            if (string.IsNullOrWhiteSpace(settingKey)) throw new ArgumentException("A setting key is required.");
            SystemSetting setting = repository.GetByKey(settingKey.Trim());
            if (setting == null) throw new InvalidOperationException("The requested setting does not exist in the database.");
            return setting;
        }

        private static string ValidateValue(SystemSetting setting, string settingValue)
        {
            if (string.IsNullOrWhiteSpace(settingValue)) throw new ArgumentException("A setting value is required.");
            string value = settingValue.Trim();
            if (setting.ValueType == "Integer")
            {
                int integerValue;
                if (!int.TryParse(value, out integerValue) || integerValue < 1 || integerValue > 365)
                    throw new ArgumentException("The setting must be an integer from 1 to 365.");
            }
            else if (setting.ValueType != "String")
            {
                decimal decimalValue;
                if (setting.ValueType != "Decimal" || !decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimalValue) || decimalValue < 0M)
                    throw new ArgumentException("The setting must be a valid non-negative decimal value.");
                return decimalValue.ToString("0.00", CultureInfo.InvariantCulture);
            }
            return value;
        }

        private static int RequireAuthenticatedUser()
        {
            if (UserSession.CurrentUserId <= 0) throw new UnauthorizedAccessException("An authenticated user is required to update settings.");
            return UserSession.CurrentUserId;
        }
    }
}
