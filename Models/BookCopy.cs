using System;

namespace LibraryManagementSystem.Models
{
    public class BookCopy
    {
        public int BookCopyId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string AuthorName { get; set; }
        public string AccessionNumber { get; set; }
        // Stored as accession_number for backward compatibility with the schema.
        public string CopyNumber
        {
            get { return AccessionNumber; }
            set { AccessionNumber = value; }
        }
        public string ConditionCode { get; set; }
        public string AvailabilityStatus { get; set; }
        public DateTime? AcquisitionDate { get; set; }
        public string ShelfLocation { get; set; }
        public string Notes { get; set; }
    }
}
