using System;
using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IActivityLogRepository
    {
        List<ActivityLog> Search(string text, DateTime? from, DateTime? through, string action, int offset, int pageSize);
        int Count(string text, DateTime? from, DateTime? through, string action);
        List<string> GetActionCodes();
    }
}
