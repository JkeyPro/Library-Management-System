using System;
using System.Collections.Generic;
using System.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.DBContext
{
    public class MemberRepository : IMemberRepository
    {
        private readonly MySqlLibraryContext context;

        public MemberRepository() : this(new MySqlLibraryContext()) { }

        public MemberRepository(MySqlLibraryContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            this.context = context;
        }

        public List<Member> GetAll()
        {
            return Query(null, null);
        }

        public Member GetById(int memberId)
        {
            List<Member> members = Query("member_id = @member_id", c => c.Parameters.AddWithValue("@member_id", memberId));
            return members.Count == 0 ? null : members[0];
        }

        public List<Member> Search(string searchTerm)
        {
            const string filter = "(member_number LIKE @search OR first_name LIKE @search OR middle_name LIKE @search OR last_name LIKE @search OR email LIKE @search OR contact_number LIKE @search OR department LIKE @search OR status LIKE @search)";
            return Query(filter, c => c.Parameters.AddWithValue("@search", "%" + searchTerm + "%"));
        }

        public void Add(Member member)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction=connection.BeginTransaction())
                {
                    try { using(MySqlCommand command=connection.CreateCommand()) { command.Transaction=transaction; command.CommandText="INSERT INTO members (member_number, first_name, middle_name, last_name, gender, member_type, department, email, contact_number, address, registration_date, status) VALUES (@member_number, @first_name, @middle_name, @last_name, @gender, @member_type, @department, @email, @contact_number, @address, @registration_date, @status)"; AddParameters(command,member,true); Execute(command,"This member number already exists."); member.MemberId=Convert.ToInt32(command.LastInsertedId); }
                        ActivityLogRepository.Insert(connection,transaction,UserSession.CurrentUserId,"MEMBER_CREATED","members",member.MemberId.ToString(),"Created member record."); transaction.Commit(); }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        public void Update(Member member)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction=connection.BeginTransaction())
                {
                    try { using(MySqlCommand command=connection.CreateCommand()) { command.Transaction=transaction; command.CommandText="UPDATE members SET first_name=@first_name, middle_name=@middle_name, last_name=@last_name, gender=@gender, member_type=@member_type, department=@department, email=@email, contact_number=@contact_number, address=@address, registration_date=@registration_date, status=@status WHERE member_id=@member_id"; AddParameters(command,member,false); command.Parameters.AddWithValue("@member_id",member.MemberId); if(Execute(command,"The member could not be updated because a unique value already exists.")==0) throw new InvalidOperationException("The member could not be found in the database."); }
                        ActivityLogRepository.Insert(connection,transaction,UserSession.CurrentUserId,"MEMBER_UPDATED","members",member.MemberId.ToString(),"Updated member record."); transaction.Commit(); }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        public void Deactivate(int memberId)
        {
            using (MySqlConnection connection = context.CreateConnection())
            {
                connection.Open();
                using(MySqlTransaction transaction=connection.BeginTransaction())
                {
                    try { using(MySqlCommand command=new MySqlCommand("UPDATE members SET status='Inactive' WHERE member_id=@member_id",connection,transaction)) { command.Parameters.AddWithValue("@member_id",memberId); if(command.ExecuteNonQuery()==0)throw new InvalidOperationException("The member could not be found in the database."); }
                        ActivityLogRepository.Insert(connection,transaction,UserSession.CurrentUserId,"MEMBER_DEACTIVATED","members",memberId.ToString(),"Deactivated member record."); transaction.Commit(); }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private List<Member> Query(string filter, Action<MySqlCommand> addParameters)
        {
            string sql = "SELECT member_id, member_number, first_name, middle_name, last_name, gender, member_type, department, email, contact_number, address, registration_date, status FROM members";
            if (!string.IsNullOrWhiteSpace(filter)) sql += " WHERE " + filter;
            sql += " ORDER BY last_name, first_name, member_number";
            List<Member> records = new List<Member>();
            using (MySqlConnection connection = context.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                if (addParameters != null) addParameters(command);
                connection.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) records.Add(Map(reader));
            }
            return records;
        }

        private static Member Map(IDataRecord record)
        {
            return new Member
            {
                MemberId = Convert.ToInt32(record["member_id"]),
                MemberNumber = Convert.ToString(record["member_number"]),
                FirstName = Convert.ToString(record["first_name"]),
                MiddleName = record["middle_name"] == DBNull.Value ? string.Empty : Convert.ToString(record["middle_name"]),
                LastName = Convert.ToString(record["last_name"]),
                Gender = record["gender"] == DBNull.Value ? string.Empty : Convert.ToString(record["gender"]),
                MemberType = Convert.ToString(record["member_type"]),
                Department = record["department"] == DBNull.Value ? string.Empty : Convert.ToString(record["department"]),
                Email = record["email"] == DBNull.Value ? string.Empty : Convert.ToString(record["email"]),
                ContactNumber = record["contact_number"] == DBNull.Value ? string.Empty : Convert.ToString(record["contact_number"]),
                Address = record["address"] == DBNull.Value ? string.Empty : Convert.ToString(record["address"]),
                RegistrationDate = Convert.ToDateTime(record["registration_date"]),
                Status = Convert.ToString(record["status"])
            };
        }

        private static void AddParameters(MySqlCommand command, Member member, bool includeNumber)
        {
            if (includeNumber) command.Parameters.AddWithValue("@member_number", member.MemberNumber.Trim());
            command.Parameters.AddWithValue("@first_name", member.FirstName.Trim());
            command.Parameters.AddWithValue("@middle_name", ToDbValue(member.MiddleName));
            command.Parameters.AddWithValue("@last_name", member.LastName.Trim());
            command.Parameters.AddWithValue("@gender", ToDbValue(member.Gender));
            command.Parameters.AddWithValue("@member_type", member.MemberType.Trim());
            command.Parameters.AddWithValue("@department", ToDbValue(member.Department));
            command.Parameters.AddWithValue("@email", ToDbValue(member.Email));
            command.Parameters.AddWithValue("@contact_number", ToDbValue(member.ContactNumber));
            command.Parameters.AddWithValue("@address", ToDbValue(member.Address));
            command.Parameters.AddWithValue("@registration_date", member.RegistrationDate.Date);
            command.Parameters.AddWithValue("@status", member.Status.Trim());
        }

        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static int Execute(MySqlCommand command, string duplicateMessage)
        {
            try { return command.ExecuteNonQuery(); }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException(duplicateMessage, ex);
            }
        }
    }
}
