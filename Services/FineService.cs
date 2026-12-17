using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class FineService
    {
        private readonly IFineRepository repository;

        public FineService() : this(new DBContext.FineRepository()) { }
        public FineService(IFineRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public FineSummary GetSummary()
        {
            AuthorizationGuard.Require("PENALTY_VIEW");
            return repository.GetSummary();
        }

        public List<FineRecord> GetFines()
        {
            AuthorizationGuard.Require("PENALTY_VIEW");
            return repository.GetFines();
        }

        public List<PaymentRecord> GetPayments()
        {
            AuthorizationGuard.Require("PENALTY_VIEW");
            return repository.GetPayments();
        }

        public List<OverdueMemberRecord> GetOverdueMembers()
        {
            AuthorizationGuard.Require("PENALTY_VIEW");
            return repository.GetOverdueMembers();
        }

        public PaymentRecord RecordPayment(int penaltyId, decimal amount, string method, string reference, string notes)
        {
            AuthorizationGuard.Require("PAYMENT_CREATE");
            if (penaltyId <= 0) throw new ArgumentException("A valid fine is required.");
            if (amount <= 0M) throw new ArgumentException("Payment amount must be greater than zero.");
            if (string.IsNullOrWhiteSpace(method)) throw new ArgumentException("Select a payment method.");
            if (!string.Equals(method, "Cash", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(method, "GCash", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(method, "Other", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Select a valid payment method.");
            if (UserSession.CurrentUserId <= 0) throw new UnauthorizedAccessException("An authenticated staff user is required.");
            return repository.RecordPayment(penaltyId, amount, method, reference, notes, UserSession.CurrentUserId);
        }
    }
}
