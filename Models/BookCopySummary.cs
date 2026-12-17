namespace LibraryManagementSystem.Models
{
    public class BookCopySummary
    {
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int BorrowedCopies { get; set; }
        public int DamagedCopies { get; set; }
        public int LostCopies { get; set; }
    }
}
