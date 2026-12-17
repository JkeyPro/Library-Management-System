namespace LibraryManagementSystem.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
        public string Status { get; set; }

        public string FullName
        {
            get { return (FirstName + " " + MiddleName + " " + LastName).Replace("  ", " ").Trim(); }
        }
    }
}
