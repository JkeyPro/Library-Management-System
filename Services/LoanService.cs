using System;
using System.Collections.Generic;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using System.Linq;
using System.Globalization;

namespace LibraryManagementSystem.Services
{
    public class LoanService
    {
        public const string DailyOverduePenaltyRateKey = "daily_overdue_penalty_rate";
        private readonly ILoanRepository repository;
        private readonly SettingsService settingsService;

        public LoanService() : this(new LoanRepository(), new SettingsService(new SettingsRepository())) { }
        public LoanService(ILoanRepository repository, SettingsService settingsService)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (settingsService == null) throw new ArgumentNullException("settingsService");
            this.repository = repository;
            this.settingsService = settingsService;
        }

        public List<Loan> GetAll()
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            return repository.GetAll();
        }

        public List<Loan> Search(string searchTerm, string status)
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            return repository.Search(searchTerm, status);
        }

        public List<Loan> GetReturnableLoans(string searchTerm)
        {
            AuthorizationGuard.Require("LOAN_RETURN");
            return repository.Search(searchTerm, "Returnable");
        }

        public List<Member> GetEligibleMembers(string searchTerm)
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            return repository.GetEligibleMembers(searchTerm);
        }

        public decimal GetUnpaidFineBalance(int memberId)
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            return repository.GetUnpaidFineBalance(memberId);
        }

        public List<BookCopy> GetAvailableCopies(string searchTerm)
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            return repository.GetAvailableCopies(searchTerm);
        }

        public DateTime GetDefaultDueDate(DateTime borrowDate)
        {
            SystemSetting setting = settingsService.GetByKey(SettingsService.DefaultLoanPeriodKey);
            if (setting == null) throw new InvalidOperationException("The default loan period setting is missing.");
            int days;
            if (!int.TryParse(setting.SettingValue, out days) || days < 1 || days > 365)
                throw new InvalidOperationException("The default loan period setting is invalid.");
            return borrowDate.Date.AddDays(days);
        }

        public int Issue(int memberId, int bookCopyId, DateTime borrowDate, string notes)
        {
            AuthorizationGuard.Require("LOAN_CREATE");
            if (memberId <= 0) throw new ArgumentException("A valid member is required.");
            if (bookCopyId <= 0) throw new ArgumentException("A valid available book copy is required.");
            if (UserSession.CurrentUserId <= 0) throw new UnauthorizedAccessException("An authenticated staff user is required.");
            DateTime dueDate = GetDefaultDueDate(borrowDate);
            if (repository.GetUnpaidFineBalance(memberId) > 0) throw new InvalidOperationException("This member has unpaid fines and cannot borrow until they are settled.");
            Loan loan = new Loan { MemberId = memberId, BookCopyId = bookCopyId, ProcessedByUserId = UserSession.CurrentUserId, BorrowDate = borrowDate, DueDate = dueDate, Notes = notes };
            repository.Issue(loan);
            return loan.LoanId;
        }

        public void Borrow(string isbn, string memberNumber, DateTime dueDate)
        {
            throw new NotSupportedException("Use the database-backed Loans form to issue loans.");
        }

        public void Return(int loanId)
        {
            Return(loanId, DateTime.Now, "Good", string.Empty);
        }

        public void Return(int loanId, DateTime returnDate, string conditionCode, string notes)
        {
            AuthorizationGuard.Require("LOAN_RETURN");
            if (loanId <= 0) throw new ArgumentException("A valid loan is required.");
            if (returnDate == DateTime.MinValue) throw new ArgumentException("A valid return date is required.");
            if (!new[] { "Good", "Fair", "Damaged", "Lost" }.Contains(conditionCode)) throw new ArgumentException("Select a valid book condition.");
            if (UserSession.CurrentUserId <= 0) throw new UnauthorizedAccessException("An authenticated staff user is required.");
            repository.ReturnBook(loanId, returnDate, conditionCode, notes, UserSession.CurrentUserId);
        }

        public decimal GetDailyPenaltyRate()
        {
            SystemSetting setting = settingsService.GetByKey(DailyOverduePenaltyRateKey);
            if (setting == null) throw new InvalidOperationException("The daily overdue penalty rate setting is missing.");
            decimal rate;
            if (!decimal.TryParse(setting.SettingValue, NumberStyles.Number, CultureInfo.InvariantCulture, out rate) || rate < 0M)
                throw new InvalidOperationException("The daily overdue penalty rate setting is invalid.");
            return rate;
        }

        public static int CalculateOverdueDays(DateTime dueDate, DateTime returnDate) { return Math.Max(0, (returnDate.Date - dueDate.Date).Days); }
        public static decimal CalculatePenalty(decimal dailyRate, int overdueDays) { return Math.Round(dailyRate * overdueDays, 2, MidpointRounding.AwayFromZero); }
    }
}
