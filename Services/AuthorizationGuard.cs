using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Services
{
    public static class AuthorizationGuard
    {
        public static void Require(string permissionCode)
        {
            UserSession.RequirePermission(permissionCode);
        }
    }
}
