using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    internal static class TemporaryLibraryData
    {
        internal static readonly List<BookRecord> Books = new List<BookRecord>();
        internal static readonly List<MemberRecord> Members = new List<MemberRecord>();
        internal static readonly List<LoanRecord> Loans = new List<LoanRecord>();
        internal static readonly List<Models.Author> Authors = new List<Models.Author>();
        internal static readonly List<Models.Publisher> Publishers = new List<Models.Publisher>();
        internal static readonly List<Models.Category> Categories = new List<Models.Category>();
        internal static string LibraryName = "Bonga Library";
        internal static int LoanPeriodDays = 14;
        private static int nextLoanId = 1;

        internal static int NextLoanId()
        {
            return nextLoanId++;
        }

        internal static void Reset()
        {
            Books.Clear();
            Members.Clear();
            Loans.Clear();
            Authors.Clear();
            Publishers.Clear();
            Categories.Clear();
            nextLoanId = 1;
        }
    }

    internal class BookRecord
    {
        internal string ISBN { get; set; }
        internal string Title { get; set; }
        internal string Category { get; set; }
        internal string Author { get; set; }
        internal string Publisher { get; set; }
        internal string PublicationYear { get; set; }
        internal string Edition { get; set; }
        internal string Description { get; set; }
        internal bool IsBorrowed { get; set; }
    }

    internal class MemberRecord
    {
        internal string MemberNumber { get; set; }
        internal string Name { get; set; }
        internal string Status { get; set; }
    }

    internal class LoanRecord
    {
        internal int LoanId { get; set; }
        internal BookRecord Book { get; set; }
        internal MemberRecord Member { get; set; }
        internal DateTime BorrowDate { get; set; }
        internal DateTime DueDate { get; set; }
        internal DateTime? ReturnDate { get; set; }
    }
}
