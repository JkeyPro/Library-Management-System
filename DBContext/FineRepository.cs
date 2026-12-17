using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class FineRepository : IFineRepository
    {
        private readonly MySqlLibraryContext context;

        public FineRepository() : this(new MySqlLibraryContext()) { }
        public FineRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public FineSummary GetSummary()
        {
            const string sql = @"SELECT
                    COALESCE(SUM(CASE WHEN p.status <> 'Cancelled' THEN p.assessed_amount ELSE 0 END), 0) total_fines,
                    COALESCE(SUM(CASE WHEN p.status <> 'Cancelled' THEN p.paid_amount ELSE 0 END), 0) collected_payments,
                    COALESCE(SUM(CASE WHEN p.status IN ('Open','PartiallyPaid') THEN p.assessed_amount-p.paid_amount-p.waived_amount ELSE 0 END), 0) outstanding_balance,
                    COUNT(DISTINCT CASE WHEN p.status IN ('Open','PartiallyPaid') AND p.assessed_amount-p.paid_amount-p.waived_amount > 0 THEN l.member_id END) unpaid_members
                FROM penalties p INNER JOIN loans l ON l.loan_id=p.loan_id";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return new FineSummary();
                    return new FineSummary
                    {
                        TotalFines = Convert.ToDecimal(reader["total_fines"]),
                        CollectedPayments = Convert.ToDecimal(reader["collected_payments"]),
                        OutstandingBalance = Convert.ToDecimal(reader["outstanding_balance"]),
                        UnpaidMembers = Convert.ToInt32(reader["unpaid_members"])
                    };
                }
            }
        }

        public List<FineRecord> GetFines()
        {
            const string sql = @"SELECT p.penalty_id,p.loan_id,l.member_id,
                    CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) member_name,
                    m.member_number,b.title book_title,l.due_date,r.return_date,
                    p.overdue_days,p.assessed_amount,p.paid_amount,p.waived_amount,p.status
                FROM penalties p
                INNER JOIN loans l ON l.loan_id=p.loan_id
                INNER JOIN members m ON m.member_id=l.member_id
                INNER JOIN book_copies bc ON bc.book_copy_id=l.book_copy_id
                INNER JOIN books b ON b.book_id=bc.book_id
                LEFT JOIN returns r ON r.loan_id=l.loan_id
                ORDER BY p.assessed_at DESC,p.penalty_id DESC";
            List<FineRecord> result = new List<FineRecord>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) result.Add(MapFine(reader));
            }
            return result;
        }

        public List<PaymentRecord> GetPayments()
        {
            const string sql = @"SELECT pay.payment_id,pay.payment_reference,pay.member_id,
                    CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) member_name,
                    pay.amount,pay.payment_method,pay.payment_date,pay.notes,
                    u.username received_by,
                    GROUP_CONCAT(pa.penalty_id ORDER BY pa.penalty_id SEPARATOR ', ') fine_ids
                FROM payments pay
                INNER JOIN members m ON m.member_id=pay.member_id
                INNER JOIN users u ON u.user_id=pay.received_by_user_id
                LEFT JOIN payment_allocations pa ON pa.payment_id=pay.payment_id
                GROUP BY pay.payment_id,pay.payment_reference,pay.member_id,m.first_name,m.middle_name,m.last_name,
                    pay.amount,pay.payment_method,pay.payment_date,pay.notes,u.username
                ORDER BY pay.payment_date DESC,pay.payment_id DESC";
            List<PaymentRecord> result = new List<PaymentRecord>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) result.Add(new PaymentRecord
                    {
                        PaymentId = Convert.ToInt32(reader["payment_id"]),
                        PaymentReference = Convert.ToString(reader["payment_reference"]),
                        MemberId = Convert.ToInt32(reader["member_id"]),
                        MemberName = Convert.ToString(reader["member_name"]),
                        Amount = Convert.ToDecimal(reader["amount"]),
                        PaymentMethod = Convert.ToString(reader["payment_method"]),
                        PaymentDate = Convert.ToDateTime(reader["payment_date"]),
                        Notes = reader["notes"] == DBNull.Value ? string.Empty : Convert.ToString(reader["notes"]),
                        ReceivedBy = Convert.ToString(reader["received_by"]),
                        FineIds = reader["fine_ids"] == DBNull.Value ? string.Empty : Convert.ToString(reader["fine_ids"])
                    });
            }
            return result;
        }

        public List<OverdueMemberRecord> GetOverdueMembers()
        {
            const string sql = @"SELECT l.member_id,CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) member_name,
                    m.member_number,COUNT(p.penalty_id) unpaid_fines,
                    SUM(p.assessed_amount-p.paid_amount-p.waived_amount) outstanding_balance,
                    MIN(l.due_date) oldest_due_date
                FROM penalties p INNER JOIN loans l ON l.loan_id=p.loan_id
                INNER JOIN members m ON m.member_id=l.member_id
                WHERE p.status IN ('Open','PartiallyPaid')
                  AND p.assessed_amount-p.paid_amount-p.waived_amount > 0
                GROUP BY l.member_id,m.first_name,m.middle_name,m.last_name,m.member_number
                ORDER BY outstanding_balance DESC,member_name";
            List<OverdueMemberRecord> result = new List<OverdueMemberRecord>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) result.Add(new OverdueMemberRecord
                    {
                        MemberId = Convert.ToInt32(reader["member_id"]),
                        MemberName = Convert.ToString(reader["member_name"]),
                        MemberNumber = Convert.ToString(reader["member_number"]),
                        UnpaidFines = Convert.ToInt32(reader["unpaid_fines"]),
                        OutstandingBalance = Convert.ToDecimal(reader["outstanding_balance"]),
                        OldestDueDate = reader["oldest_due_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["oldest_due_date"])
                    });
            }
            return result;
        }

        public PaymentRecord RecordPayment(int penaltyId, decimal amount, string paymentMethod, string reference, string notes, int receivedByUserId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction current = connection.BeginTransaction())
                {
                    try
                    {
                        decimal assessed; decimal paid; decimal waived; int memberId; string memberName; string bookTitle;
                        using (MySqlCommand command = new MySqlCommand(@"SELECT p.assessed_amount,p.paid_amount,p.waived_amount,l.member_id,
                                CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) member_name,b.title book_title
                            FROM penalties p INNER JOIN loans l ON l.loan_id=p.loan_id
                            INNER JOIN members m ON m.member_id=l.member_id
                            INNER JOIN book_copies bc ON bc.book_copy_id=l.book_copy_id
                            INNER JOIN books b ON b.book_id=bc.book_id
                            WHERE p.penalty_id=@penalty_id FOR UPDATE", connection, current))
                        {
                            command.Parameters.AddWithValue("@penalty_id", penaltyId);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The selected fine could not be found.");
                                assessed = Convert.ToDecimal(reader["assessed_amount"]);
                                paid = Convert.ToDecimal(reader["paid_amount"]);
                                waived = Convert.ToDecimal(reader["waived_amount"]);
                                memberId = Convert.ToInt32(reader["member_id"]);
                                memberName = Convert.ToString(reader["member_name"]);
                                bookTitle = Convert.ToString(reader["book_title"]);
                            }
                        }
                        decimal outstanding = assessed - paid - waived;
                        if (outstanding <= 0M) throw new InvalidOperationException("This fine has no outstanding balance.");
                        if (amount > outstanding) throw new InvalidOperationException("Payment cannot exceed the outstanding balance of " + outstanding.ToString("N2") + ".");

                        string normalizedMethod = string.Equals(paymentMethod, "GCash", StringComparison.OrdinalIgnoreCase) ? "BankTransfer" : paymentMethod;
                        string paymentReference = string.IsNullOrWhiteSpace(reference)
                            ? "PAY-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()
                            : reference.Trim();
                        int paymentId;
                        using (MySqlCommand insert = new MySqlCommand(@"INSERT INTO payments (member_id,received_by_user_id,payment_reference,amount,payment_method,notes)
                            VALUES (@member_id,@user_id,@reference,@amount,@method,@notes)", connection, current))
                        {
                            insert.Parameters.AddWithValue("@member_id", memberId);
                            insert.Parameters.AddWithValue("@user_id", receivedByUserId);
                            insert.Parameters.AddWithValue("@reference", paymentReference);
                            insert.Parameters.AddWithValue("@amount", amount);
                            insert.Parameters.AddWithValue("@method", normalizedMethod);
                            insert.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim());
                            insert.ExecuteNonQuery();
                        }
                        using (MySqlCommand id = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, current)) paymentId = Convert.ToInt32(id.ExecuteScalar());
                        using (MySqlCommand allocation = new MySqlCommand("INSERT INTO payment_allocations (payment_id,penalty_id,allocated_amount) VALUES (@payment_id,@penalty_id,@amount)", connection, current))
                        {
                            allocation.Parameters.AddWithValue("@payment_id", paymentId);
                            allocation.Parameters.AddWithValue("@penalty_id", penaltyId);
                            allocation.Parameters.AddWithValue("@amount", amount);
                            allocation.ExecuteNonQuery();
                        }
                        ActivityLogRepository.Insert(connection, current, receivedByUserId, "PAYMENT_RECORDED", "payments", paymentId.ToString(), "Recorded payment " + paymentReference + " for fine " + penaltyId + ".");
                        current.Commit();
                        return new PaymentRecord { PaymentId = paymentId, PaymentReference = paymentReference, MemberId = memberId, MemberName = memberName, Amount = amount, PaymentMethod = paymentMethod, PaymentDate = DateTime.Now, Notes = notes ?? string.Empty, ReceivedBy = UserSession.Username, FineIds = penaltyId.ToString() };
                    }
                    catch { current.Rollback(); throw; }
                }
            }
        }

        private static FineRecord MapFine(IDataRecord reader)
        {
            return new FineRecord
            {
                PenaltyId = Convert.ToInt32(reader["penalty_id"]), LoanId = Convert.ToInt32(reader["loan_id"]), MemberId = Convert.ToInt32(reader["member_id"]),
                MemberName = Convert.ToString(reader["member_name"]), MemberNumber = Convert.ToString(reader["member_number"]), BookTitle = Convert.ToString(reader["book_title"]),
                DueDate = Convert.ToDateTime(reader["due_date"]), ReturnDate = reader["return_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["return_date"]),
                DaysOverdue = Convert.ToInt32(reader["overdue_days"]), FineAmount = Convert.ToDecimal(reader["assessed_amount"]), AmountPaid = Convert.ToDecimal(reader["paid_amount"]),
                WaivedAmount = Convert.ToDecimal(reader["waived_amount"]), Status = Convert.ToString(reader["status"])
            };
        }
    }
}
