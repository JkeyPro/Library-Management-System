using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IUserRepository
    {
        UserCredential FindByUsername(string username);
        User GetById(int userId);
        List<User> GetUsers(string searchTerm, string roleName, string status);
        List<string> GetPermissions(int userId);
        int CountUsers();
        void Create(User user, string passwordHash);
        void CreateFirstAdmin(User user, string passwordHash);
        void Update(User user);
        void ResetPassword(int userId, string passwordHash);
        void UpdateLastLogin(int userId);
        void UpdateStatus(int userId, string status);
        void RecordActivity(int userId, string actionCode, string entityName, int entityId, string description);
        string GetDeleteBlockReason(int userId);
        void Delete(int userId);
    }
}
