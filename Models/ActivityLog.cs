using System;

namespace LibraryManagementSystem.Models
{
    public class ActivityLog
    {
        public long ActivityLogId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string RoleName { get; set; }
        public string ActionCode { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string Description { get; set; }
    }
}
