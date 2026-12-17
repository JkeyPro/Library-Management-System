using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class UserCredential
    {
        public User User { get; set; }
        public string PasswordHash { get; set; }
        public List<string> Permissions { get; set; }
    }
}
