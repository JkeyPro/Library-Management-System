using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string RoleName { get; set; }
        public List<string> Permissions { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
