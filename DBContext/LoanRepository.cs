using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class LoanRepository : ILoanRepository
    {
        private readonly MySqlLibraryContext context;
        public LoanRepository() : this(new MySqlLibraryContext()) { }
        public LoanRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<Loan> GetAll() { return Query(null, null); }

        public Loan GetById(int loanId)
        {
            List<Loan> loans = Query("l.loan_id=@loan_id", c => c.Parameters.AddWithValue("@loan_id", loanId));
            return loans.Count == 0 ? null : loans[0];
        }

        public List<Loan> Search(string searchTerm, string status)
        {
            List<string> filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchTerm)) filters.Add("(m.member_number LIKE @search OR CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) LIKE @search OR b.title LIKE @search OR b.isbn LIKE @search OR bc.accession_number LIKE @search OR CAST(l.loan_id AS CHAR) LIKE @search)");
            if (status == "Returnable") filters.Add("l.status IN ('Active','Overdue')");
            else if (!string.IsNullOrWhiteSpace(status) && status != "All") filters.Add("l.status=@status");
            string filter = filters.Count == 0 ? null : string.Join(" AND ", filters);
            return Query(filter, c => { if (!string.IsNullOrWhiteSpace(searchTerm)) c.Parameters.AddWithValue("@search", "%" + searchTerm.Trim() + "%"); if (!string.IsNullOrWhiteSpace(status) && status != "All" && status != "Returnable") c.Parameters.AddWithValue("@status", status); });
        }

        public List<BookCopy> GetAvailableCopies(string searchTerm)
        {
            const string sql = "SELECT bc.book_copy_id, bc.book_id, b.title AS book_title, (SELECT GROUP_CONCAT(DISTINCT CONCAT_WS(' ',a.first_name,a.middle_name,a.last_name) ORDER BY a.last_name SEPARATOR ', ') FROM book_authors ba INNER JOIN authors a ON a.author_id=ba.author_id WHERE ba.book_id=b.book_id) AS author_name, bc.accession_number, bc.condition_code, bc.availability_status, bc.acquisition_date, bc.shelf_location, bc.notes FROM book_copies bc INNER JOIN books b ON b.book_id=bc.book_id WHERE b.status='Active' AND bc.availability_status='Available' AND bc.condition_code IN ('Good','Fair') AND (@search='' OR b.title LIKE @like_search OR b.isbn LIKE @like_search OR EXISTS (SELECT 1 FROM book_authors ba INNER JOIN authors a ON a.author_id=ba.author_id WHERE ba.book_id=b.book_id AND CONCAT_WS(' ',a.first_name,a.middle_name,a.last_name) LIKE @like_search)) ORDER BY b.title, bc.accession_number";
            List<BookCopy> copies = new List<BookCopy>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                string term = (searchTerm ?? string.Empty).Trim(); command.Parameters.AddWithValue("@search", term); command.Parameters.AddWithValue("@like_search", "%" + term + "%"); connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader()) while (reader.Read()) copies.Add(new BookCopy { BookCopyId=Convert.ToInt32(reader["book_copy_id"]), BookId=Convert.ToInt32(reader["book_id"]), BookTitle=Convert.ToString(reader["book_title"]), AuthorName=reader["author_name"]==DBNull.Value?string.Empty:Convert.ToString(reader["author_name"]), AccessionNumber=Convert.ToString(reader["accession_number"]), ConditionCode=Convert.ToString(reader["condition_code"]), AvailabilityStatus=Convert.ToString(reader["availability_status"]) });
            }
            return copies;
        }

        public List<Member> GetEligibleMembers(string searchTerm)
        {
            const string sql = "SELECT member_id, member_number, first_name, middle_name, last_name, gender, member_type, department, email, contact_number, address, registration_date, status FROM members WHERE (@search='' OR member_number LIKE @like_search OR email LIKE @like_search OR CONCAT_WS(' ',first_name,middle_name,last_name) LIKE @like_search) ORDER BY status='Active' DESC, last_name, first_name";
            List<Member> members = new List<Member>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                string term = (searchTerm ?? string.Empty).Trim(); command.Parameters.AddWithValue("@search", term); command.Parameters.AddWithValue("@like_search", "%" + term + "%"); connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader()) while (reader.Read()) members.Add(new Member { MemberId=Convert.ToInt32(reader["member_id"]), MemberNumber=Convert.ToString(reader["member_number"]), FirstName=Convert.ToString(reader["first_name"]), MiddleName=reader["middle_name"]==DBNull.Value?string.Empty:Convert.ToString(reader["middle_name"]), LastName=Convert.ToString(reader["last_name"]), MemberType=reader["member_type"]==DBNull.Value?string.Empty:Convert.ToString(reader["member_type"]), Department=reader["department"]==DBNull.Value?string.Empty:Convert.ToString(reader["department"]), Email=reader["email"]==DBNull.Value?string.Empty:Convert.ToString(reader["email"]), ContactNumber=reader["contact_number"]==DBNull.Value?string.Empty:Convert.ToString(reader["contact_number"]), Status=Convert.ToString(reader["status"]) });
            }
            return members;
        }

        public decimal GetUnpaidFineBalance(int memberId)
        {
            const string sql = "SELECT COALESCE(SUM(p.assessed_amount-p.paid_amount-p.waived_amount),0) FROM penalties p INNER JOIN loans l ON l.loan_id=p.loan_id WHERE l.member_id=@member_id AND p.status IN ('Open','PartiallyPaid')";
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@member_id", memberId);
                connection.Open();
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        public void Issue(Loan loan)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open(); using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand member = new MySqlCommand("SELECT status FROM members WHERE member_id=@member_id FOR UPDATE", connection, transaction))
                        { member.Parameters.AddWithValue("@member_id", loan.MemberId); object status=member.ExecuteScalar(); if(status==null) throw new InvalidOperationException("The member could not be found."); if(Convert.ToString(status)!="Active") throw new InvalidOperationException("Only active members can borrow books."); }
                        using (MySqlCommand copy = new MySqlCommand("SELECT bc.availability_status, bc.condition_code, b.status AS book_status FROM book_copies bc INNER JOIN books b ON b.book_id=bc.book_id WHERE bc.book_copy_id=@book_copy_id FOR UPDATE", connection, transaction))
                        {
                            copy.Parameters.AddWithValue("@book_copy_id", loan.BookCopyId);
                            using (MySqlDataReader reader = copy.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The book copy could not be found.");
                                string availability = Convert.ToString(reader["availability_status"]);
                                string condition = Convert.ToString(reader["condition_code"]);
                                string bookStatus = Convert.ToString(reader["book_status"]);
                                if (!string.Equals(bookStatus, "Active", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Only active book titles can be borrowed.");
                                if (!string.Equals(availability, "Available", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("This book copy is already borrowed or unavailable.");
                                if (!string.Equals(condition, "Good", StringComparison.OrdinalIgnoreCase) && !string.Equals(condition, "Fair", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Only Good or Fair book copies can be borrowed.");
                            }
                        }
                        using (MySqlCommand insert = new MySqlCommand("INSERT INTO loans (book_copy_id, member_id, processed_by_user_id, borrow_date, due_date, status, notes) VALUES (@book_copy_id,@member_id,@user_id,@borrow_date,@due_date,'Active',@notes)", connection, transaction))
                        { AddLoanParameters(insert, loan); insert.Parameters.AddWithValue("@user_id", loan.ProcessedByUserId); insert.ExecuteNonQuery(); }
                        using (MySqlCommand idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction)) loan.LoanId = Convert.ToInt32(idCommand.ExecuteScalar());
                        using (MySqlCommand update = new MySqlCommand("UPDATE book_copies SET availability_status='Borrowed' WHERE book_copy_id=@book_copy_id AND availability_status='Available'", connection, transaction))
                        { update.Parameters.AddWithValue("@book_copy_id", loan.BookCopyId); if(update.ExecuteNonQuery()!=1) throw new InvalidOperationException("The book copy became unavailable before it could be issued."); }
                        ActivityLogRepository.Insert(connection, transaction, loan.ProcessedByUserId, "LOAN_CREATED", "loans", loan.LoanId.ToString(), "Issued a book copy to member " + loan.MemberId + ".");
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        public void Add(Loan loan) { Issue(loan); }
        public void ReturnBook(int loanId, DateTime returnDate, string conditionCode, string notes, int returnedByUserId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int copyId; int memberId; DateTime dueDate; DateTime borrowDate; string status;
                        using (MySqlCommand lockLoan = new MySqlCommand("SELECT book_copy_id,member_id,due_date,borrow_date,status FROM loans WHERE loan_id=@loan_id FOR UPDATE", connection, transaction))
                        {
                            lockLoan.Parameters.AddWithValue("@loan_id", loanId);
                            using (MySqlDataReader reader = lockLoan.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The loan could not be found.");
                                copyId = Convert.ToInt32(reader["book_copy_id"]); memberId = Convert.ToInt32(reader["member_id"]);
                                dueDate = Convert.ToDateTime(reader["due_date"]); borrowDate = Convert.ToDateTime(reader["borrow_date"]); status = Convert.ToString(reader["status"]);
                            }
                        }
                        if (status != "Active" && status != "Overdue") throw new InvalidOperationException("This loan is no longer eligible for return.");
                        if (returnDate < borrowDate) throw new InvalidOperationException("Return date cannot precede the loan date.");
                        using (MySqlCommand existing = new MySqlCommand("SELECT COUNT(*) FROM returns WHERE loan_id=@loan_id", connection, transaction))
                        { existing.Parameters.AddWithValue("@loan_id", loanId); if (Convert.ToInt32(existing.ExecuteScalar()) != 0) throw new InvalidOperationException("This loan has already been returned."); }

                        decimal dailyRate;
                        using (MySqlCommand setting = new MySqlCommand("SELECT setting_value FROM system_settings WHERE setting_key=@setting_key FOR UPDATE", connection, transaction))
                        {
                            setting.Parameters.AddWithValue("@setting_key", "daily_overdue_penalty_rate"); object value = setting.ExecuteScalar();
                            if (value == null || value == DBNull.Value) throw new InvalidOperationException("The daily_overdue_penalty_rate setting is missing.");
                            if (!decimal.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out dailyRate) || dailyRate < 0) throw new InvalidOperationException("The daily_overdue_penalty_rate setting is invalid.");
                        }
                        int overdueDays = Math.Max(0, (returnDate.Date - dueDate.Date).Days);
                        decimal amount = Math.Round(dailyRate * overdueDays, 2, MidpointRounding.AwayFromZero);
                        using (MySqlCommand insertReturn = new MySqlCommand("INSERT INTO returns (loan_id,returned_by_user_id,return_date,condition_code,notes) VALUES (@loan_id,@user_id,@return_date,@condition_code,@notes)", connection, transaction))
                        {
                            insertReturn.Parameters.AddWithValue("@loan_id", loanId); insertReturn.Parameters.AddWithValue("@user_id", returnedByUserId); insertReturn.Parameters.AddWithValue("@return_date", returnDate);
                            insertReturn.Parameters.AddWithValue("@condition_code", conditionCode); insertReturn.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim()); insertReturn.ExecuteNonQuery();
                        }
                        using (MySqlCommand updateLoan = new MySqlCommand("UPDATE loans SET status = CASE WHEN @condition_code = 'Lost' THEN 'Lost' ELSE 'Returned' END WHERE loan_id=@loan_id", connection, transaction))
                        {
                            updateLoan.Parameters.AddWithValue("@condition_code", conditionCode);
                            updateLoan.Parameters.AddWithValue("@loan_id", loanId);
                            if (updateLoan.ExecuteNonQuery() != 1) throw new InvalidOperationException("The loan status could not be updated after return.");
                        }
                        using (MySqlCommand updateCopy = new MySqlCommand(@"UPDATE book_copies
                                SET condition_code=@condition_code,
                                    availability_status=CASE
                                        WHEN @condition_code='Lost' THEN 'Lost'
                                        WHEN @condition_code='Damaged' THEN 'Maintenance'
                                        ELSE 'Available'
                                    END
                                WHERE book_copy_id=@copy_id", connection, transaction))
                        {
                            updateCopy.Parameters.AddWithValue("@condition_code", conditionCode);
                            updateCopy.Parameters.AddWithValue("@copy_id", copyId);
                            if (updateCopy.ExecuteNonQuery() != 1) throw new InvalidOperationException("The physical copy status could not be updated after return.");
                        }
                        if (amount > 0)
                        {
                            using (MySqlCommand penalty = new MySqlCommand("INSERT INTO penalties (loan_id,daily_rate,overdue_days,assessed_amount,paid_amount,waived_amount,status) VALUES (@loan_id,@daily_rate,@days,@amount,0.00,0.00,'Open')", connection, transaction))
                            { penalty.Parameters.AddWithValue("@loan_id", loanId); penalty.Parameters.AddWithValue("@daily_rate", dailyRate); penalty.Parameters.AddWithValue("@days", overdueDays); penalty.Parameters.AddWithValue("@amount", amount); penalty.ExecuteNonQuery(); }
                        }
                        using (MySqlCommand activity = new MySqlCommand("INSERT INTO activity_logs (user_id,action_code,entity_name,entity_id,description) VALUES (@user_id,'LOAN_RETURNED','loans',@entity_id,@description)", connection, transaction))
                        { activity.Parameters.AddWithValue("@user_id", returnedByUserId); activity.Parameters.AddWithValue("@entity_id", loanId.ToString()); activity.Parameters.AddWithValue("@description", "Returned loan; condition=" + conditionCode + "; overdue_days=" + overdueDays + "; penalty=" + amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); activity.ExecuteNonQuery(); }
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private List<Loan> Query(string filter, Action<MySqlCommand> addParameters)
        {
            string sql="SELECT l.loan_id,l.book_copy_id,bc.book_id,l.member_id,l.processed_by_user_id,l.borrow_date,l.due_date,l.status,l.notes,r.return_date,r.condition_code,m.member_number,CONCAT_WS(' ',m.first_name,m.middle_name,m.last_name) member_name,b.title book_title,b.isbn,bc.accession_number,u.username staff_username FROM loans l INNER JOIN members m ON m.member_id=l.member_id INNER JOIN book_copies bc ON bc.book_copy_id=l.book_copy_id INNER JOIN books b ON b.book_id=bc.book_id INNER JOIN users u ON u.user_id=l.processed_by_user_id LEFT JOIN returns r ON r.loan_id=l.loan_id"; if(!string.IsNullOrWhiteSpace(filter))sql+=" WHERE "+filter; sql+=" ORDER BY l.borrow_date DESC"; List<Loan> result=new List<Loan>(); using(MySqlConnection connection=context.CreateConnection()) using(MySqlCommand command=new MySqlCommand(sql,connection)){if(addParameters!=null)addParameters(command);connection.Open();using(MySqlDataReader reader=command.ExecuteReader())while(reader.Read())result.Add(Map(reader));} return result;
        }
        private static Loan Map(IDataRecord r){return new Loan{LoanId=Convert.ToInt32(r["loan_id"]),BookCopyId=Convert.ToInt32(r["book_copy_id"]),BookId=Convert.ToInt32(r["book_id"]),MemberId=Convert.ToInt32(r["member_id"]),ProcessedByUserId=Convert.ToInt32(r["processed_by_user_id"]),BorrowDate=Convert.ToDateTime(r["borrow_date"]),DueDate=Convert.ToDateTime(r["due_date"]),ReturnDate=r["return_date"]==DBNull.Value?(DateTime?)null:Convert.ToDateTime(r["return_date"]),ReturnCondition=r["condition_code"]==DBNull.Value?string.Empty:Convert.ToString(r["condition_code"]),Status=Convert.ToString(r["status"]),Notes=r["notes"]==DBNull.Value?string.Empty:Convert.ToString(r["notes"]),MemberNumber=Convert.ToString(r["member_number"]),MemberName=Convert.ToString(r["member_name"]),BookTitle=Convert.ToString(r["book_title"]),ISBN=Convert.ToString(r["isbn"]),AccessionNumber=Convert.ToString(r["accession_number"]),StaffUsername=Convert.ToString(r["staff_username"]) };}
        private static void AddLoanParameters(MySqlCommand c, Loan l){c.Parameters.AddWithValue("@book_copy_id",l.BookCopyId);c.Parameters.AddWithValue("@member_id",l.MemberId);c.Parameters.AddWithValue("@borrow_date",l.BorrowDate);c.Parameters.AddWithValue("@due_date",l.DueDate);c.Parameters.AddWithValue("@notes",string.IsNullOrWhiteSpace(l.Notes)?(object)DBNull.Value:l.Notes.Trim());}
    }
}
