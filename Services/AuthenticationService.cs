using System;
using System.Diagnostics;
using System.Net.Mail;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class AuthenticationService
    {
        private readonly IUserRepository repository;

        public AuthenticationService(IUserRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;   
        }

        public bool Login(string username, string password, out string errorMessage)
        {
            errorMessage = "Invalid username or password.";
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;
            UserCredential credential = repository.FindByUsername(username.Trim());
            if (credential == null || credential.User.Status != "Active" || !PasswordHasher.Verify(password, credential.PasswordHash)) return false;
            credential.User.Permissions = repository.GetPermissions(credential.User.UserId);
            UserSession.Set(credential.User);
            repository.UpdateLastLogin(credential.User.UserId);
            try { repository.RecordActivity(credential.User.UserId, "USER_LOGIN", "users", credential.User.UserId, "User signed in."); }
            catch (Exception exception) { Trace.TraceError("Unable to record successful login activity: {0}", exception.Message); }
            errorMessage = string.Empty;
            return true;
        }
            
        public void Logout()
        {
            int userId = UserSession.CurrentUserId;
            try { if (userId > 0) repository.RecordActivity(userId, "USER_LOGOUT", "users", userId, "User signed out."); }
            finally { UserSession.Clear(); }
        }

        public int GetUserCount()
        {
            return repository.CountUsers();
        }

        public void CreateFirstAdmin(string username, string password, string displayName, string email)
        {
            if (repository.CountUsers() != 0) throw new InvalidOperationException("The first administrator can only be created before any user account exists.");
            ValidateNewUser(username, password, displayName);
            repository.CreateFirstAdmin(new User { Username = username.Trim(), DisplayName = displayName.Trim(), Email = email, RoleName = "Admin", Status = "Active" }, PasswordHasher.Hash(password));
            try { UserCredential created = repository.FindByUsername(username.Trim()); if (created != null) repository.RecordActivity(created.User.UserId, "USER_CREATED", "users", created.User.UserId, "Created initial Admin account."); }
            catch (Exception exception) { Trace.TraceError("Unable to record initial Admin creation activity: {0}", exception.Message); }
        }

        public void CreateUser(User user, string password)
        {
            if (user == null) throw new ArgumentNullException("user");
            UserSession.RequirePermission("USER_MANAGE");
            ValidateNewUser(user.Username, password, user.DisplayName);
            if (user.RoleName != "Admin" && user.RoleName != "Librarian") throw new ArgumentException("The selected role is invalid.");
            if (user.RoleName == "Admin" && !string.Equals(UserSession.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Only an Admin may assign the Admin role.");
            user.Status = "Active";
            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                try { new MailAddress(user.Email.Trim()); }
                catch (FormatException) { throw new ArgumentException("A valid email address is required."); }
            }
            repository.Create(user, PasswordHasher.Hash(password));
        }

        private static void ValidateNewUser(string username, string password, string displayName)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 100) throw new ArgumentException("A valid username is required.");
            if (string.IsNullOrEmpty(password) || password.Length < 12) throw new ArgumentException("Password must contain at least 12 characters.");
            if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > 200) throw new ArgumentException("A valid display name is required.");
        }
    }
}
