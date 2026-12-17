namespace LibraryManagementSystem.Models
{
    public class SystemSetting
    {
        public int SettingId { get; set; }
        public string SettingKey { get; set; }
        public string SettingValue { get; set; }
        public string ValueType { get; set; }
        public int? UpdatedByUserId { get; set; }
    }
}
