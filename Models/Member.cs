using System;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string MemberNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string MemberType { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; }

        public string FullName
        {
            get { return (FirstName + " " + MiddleName + " " + LastName).Replace("  ", " ").Trim(); }
        }
    }
}
