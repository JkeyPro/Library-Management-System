using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class ActivityLogService
    {
        private readonly IActivityLogRepository repository;
        public ActivityLogService(IActivityLogRepository repository) { this.repository = repository ?? throw new ArgumentNullException("repository"); }
        public List<ActivityLog> Search(string text, DateTime? from, DateTime? through, string action, int offset, int pageSize)
        {
            AuthorizationGuard.Require("ACTIVITY_LOG_VIEW");
            if (offset < 0 || pageSize < 1 || pageSize > 200) throw new ArgumentOutOfRangeException("pageSize");
            return repository.Search(text, from, through, action, offset, pageSize);
        }
        public int Count(string text, DateTime? from, DateTime? through, string action)
        { AuthorizationGuard.Require("ACTIVITY_LOG_VIEW"); return repository.Count(text, from, through, action); }
        public List<string> GetActionCodes() { AuthorizationGuard.Require("ACTIVITY_LOG_VIEW"); return repository.GetActionCodes(); }
    }
}
