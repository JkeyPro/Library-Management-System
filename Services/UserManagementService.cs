using System;
using System.Collections.Generic;
using System.Net.Mail;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class UserManagementService
    {
        private readonly IUserRepository repository;
        private readonly AuthenticationService authenticationService;

        public UserManagementService(IUserRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
            authenticationService = new AuthenticationService(repository);
        }

        public List<User> GetUsers(string searchTerm, string roleName, string status)
        {
            RequireAdmin();
            return repository.GetUsers(searchTerm, roleName, status);
        }

        public void CreateLibrarian(string displayName, string username, string password, string confirmation)
        {
            CreateUser(new User
            {
                DisplayName = displayName.Trim(),
                Username = username == null ? string.Empty : username.Trim(),
                RoleName = "Librarian"
            }, password, confirmation);
        }

        public int CreateUser(User user, string password, string confirmation)
        {
            RequireAdmin();
            if (user == null) throw new ArgumentNullException("user");
            if (!string.Equals(password, confirmation, StringComparison.Ordinal)) throw new ArgumentException("Passwords do not match.");
            if (!string.Equals(user.RoleName, "Admin", StringComparison.OrdinalIgnoreCase) && !string.Equals(user.RoleName, "Librarian", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Only Admin and Librarian roles are allowed.");
            authenticationService.CreateUser(user, password);
            User created = repository.GetUsers(user.Username, string.Empty, string.Empty).Find(item => string.Equals(item.Username, user.Username, StringComparison.OrdinalIgnoreCase));
            if (created == null) throw new InvalidOperationException("The new user could not be loaded after creation.");
            repository.RecordActivity(UserSession.CurrentUserId, "USER_CREATED", "users", created.UserId, "Created a new " + created.RoleName + " account.");
            return created.UserId;
        }

        public void UpdateUser(User user) { UpdateUser(user, null, null); }

        public void UpdateUser(User user, string password, string confirmation)
        {
            RequireAdmin();
            if (user == null) throw new ArgumentNullException("user");
            if (user.UserId <= 0) throw new ArgumentException("A valid user ID is required.");
            if (user.UserId == UserSession.CurrentUserId)
                throw new InvalidOperationException("The currently signed-in Admin account cannot be edited here.");
            if (!string.Equals(user.RoleName, "Admin", StringComparison.OrdinalIgnoreCase) && !string.Equals(user.RoleName, "Librarian", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Only Admin and Librarian roles are allowed.");
            if (string.IsNullOrWhiteSpace(user.DisplayName)) throw new ArgumentException("Full name is required.");
            if (string.IsNullOrWhiteSpace(user.Username)) throw new ArgumentException("Username is required.");
            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                try { new MailAddress(user.Email.Trim()); }
                catch (FormatException) { throw new ArgumentException("A valid email address is required."); }
            }
            if (!string.IsNullOrEmpty(password) || !string.IsNullOrEmpty(confirmation))
            {
                if (!string.Equals(password, confirmation, StringComparison.Ordinal)) throw new ArgumentException("Passwords do not match.");
                ValidatePassword(password);
            }
            EnsureAdminWillRemainActive(user);
            repository.Update(user);
            if (!string.IsNullOrEmpty(password)) repository.ResetPassword(user.UserId, PasswordHasher.Hash(password));
            repository.RecordActivity(UserSession.CurrentUserId, "USER_UPDATED", "users", user.UserId, "Updated user account details and role.");
        }

        public void ResetPassword(int userId, string password, string confirmation)
        {
            RequireAdmin();
            EnsureNotCurrentUser(userId);
            if (!string.Equals(password, confirmation, StringComparison.Ordinal)) throw new ArgumentException("Passwords do not match.");
            ValidatePassword(password);
            repository.ResetPassword(userId, PasswordHasher.Hash(password));
            repository.RecordActivity(UserSession.CurrentUserId, "USER_PASSWORD_RESET", "users", userId, "Reset a user account password.");
        }

        public void Deactivate(int userId)
        {
            RequireAdmin();
            EnsureNotCurrentUser(userId);
            EnsureAdminWillRemainActive(userId, false);
            repository.UpdateStatus(userId, "Inactive");
            repository.RecordActivity(UserSession.CurrentUserId, "USER_DEACTIVATED", "users", userId, "Deactivated a user account.");
        }

        public void Reactivate(int userId)
        {
            RequireAdmin();
            EnsureNotCurrentUser(userId);
            repository.UpdateStatus(userId, "Active");
            repository.RecordActivity(UserSession.CurrentUserId, "USER_REACTIVATED", "users", userId, "Reactivated a user account.");
        }

        public string GetDeleteBlockReason(int userId)
        {
            RequireAdmin();
            EnsureNotCurrentUser(userId);
            return repository.GetDeleteBlockReason(userId);
        }

        public void Delete(int userId)
        {
            RequireAdmin();
            EnsureNotCurrentUser(userId);
            repository.Delete(userId);
        }

        private static void RequireAdmin()
        {
            UserSession.RequirePermission("USER_MANAGE");
            if (!string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Only Admin users may manage system users.");
        }

        private static void EnsureNotCurrentUser(int userId)
        {
            if (userId == UserSession.CurrentUserId)
                throw new InvalidOperationException("The currently signed-in Admin account cannot be changed or deleted.");
        }

        private void EnsureAdminWillRemainActive(User user)
        {
            EnsureAdminWillRemainActive(user.UserId, string.Equals(user.Status, "Active", StringComparison.OrdinalIgnoreCase), user.RoleName);
        }

        private void EnsureAdminWillRemainActive(int userId, bool remainsActive)
        {
            User target = repository.GetById(userId);
            if (target == null) throw new InvalidOperationException("The user could not be found.");
            EnsureAdminWillRemainActive(userId, remainsActive, target.RoleName);
        }

        private void EnsureAdminWillRemainActive(int userId, bool remainsActive, string resultingRole)
        {
            if (remainsActive && string.Equals(resultingRole, "Admin", StringComparison.OrdinalIgnoreCase)) return;
            int activeAdmins = 0;
            foreach (User user in repository.GetUsers(string.Empty, "Admin", "Active"))
                if (user.UserId != userId) activeAdmins++;
            if (activeAdmins == 0) throw new InvalidOperationException("The last active Admin account cannot be deactivated or changed to Librarian.");
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 12) throw new ArgumentException("Password must contain at least 12 characters.");
        }
    }
}
