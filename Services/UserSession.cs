using System;
using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public static class UserSession
    {
        private static User currentUser;
        public static bool IsAuthenticated { get { return currentUser != null; } }
        public static int CurrentUserId { get { return currentUser == null ? 0 : currentUser.UserId; } }
        public static string Username { get { return currentUser == null ? string.Empty : currentUser.Username; } }
        public static string Role { get { return currentUser == null ? string.Empty : currentUser.RoleName; } }
        public static string DisplayName { get { return currentUser == null ? string.Empty : currentUser.DisplayName; } }
        public static IReadOnlyList<string> Permissions { get { return currentUser == null || currentUser.Permissions == null ? new List<string>().AsReadOnly() : currentUser.Permissions.AsReadOnly(); } }

        internal static void Set(User user)
        {
            currentUser = user;
        }

        public static bool HasPermission(string permissionCode)
        {
            if (!IsAuthenticated || currentUser.Permissions == null) return false;
            foreach (string permission in currentUser.Permissions)
                if (string.Equals(permission, permissionCode, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static void RequirePermission(string permissionCode)
        {
            if (!HasPermission(permissionCode)) throw new UnauthorizedAccessException("You are not authorized to perform this action.");
        }

        public static void Clear() { currentUser = null; }
    }
}
