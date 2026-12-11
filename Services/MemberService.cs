using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class MemberService
    {
        public List<Member> GetAll()
        {
            return TemporaryLibraryData.Members.Select(ToModel).ToList();
        }

        public List<Member> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLower();
            return GetAll().Where(member =>
                (member.MemberNumber ?? string.Empty).ToLower().Contains(term) ||
                (member.FullName ?? string.Empty).ToLower().Contains(term) ||
                (member.Email ?? string.Empty).ToLower().Contains(term) ||
                (member.ContactNumber ?? string.Empty).ToLower().Contains(term)).ToList();
        }

        public void Add(Member member)
        {
            Validate(member);

            if (TemporaryLibraryData.Members.Any(item => string.Equals(item.MemberNumber, member.MemberNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A member with this member number already exists.");

            TemporaryLibraryData.Members.Add(ToRecord(member));
        }

        public void Update(string existingMemberNumber, Member member)
        {
            Validate(member);

            MemberRecord existing = TemporaryLibraryData.Members.FirstOrDefault(item => item.MemberNumber == existingMemberNumber);
            if (existing == null)
                throw new InvalidOperationException("The member could not be found.");

            if (!string.Equals(existingMemberNumber, member.MemberNumber, StringComparison.OrdinalIgnoreCase) &&
                TemporaryLibraryData.Members.Any(item => string.Equals(item.MemberNumber, member.MemberNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A member with this member number already exists.");

            existing.MemberNumber = member.MemberNumber.Trim();
            existing.Name = member.FullName;
            existing.Status = member.Status;
        }

        public void Delete(string memberNumber)
        {
            MemberRecord existing = TemporaryLibraryData.Members.FirstOrDefault(item => item.MemberNumber == memberNumber);
            if (existing == null)
                throw new InvalidOperationException("The member could not be found.");

            if (TemporaryLibraryData.Loans.Any(loan => loan.Member == existing && !loan.ReturnDate.HasValue))
                throw new InvalidOperationException("A member with an active loan cannot be deleted.");

            TemporaryLibraryData.Members.Remove(existing);
        }

        private static void Validate(Member member)
        {
            if (member == null)
                throw new ArgumentNullException("member");
            if (string.IsNullOrWhiteSpace(member.MemberNumber))
                throw new ArgumentException("Member number is required.");
            if (string.IsNullOrWhiteSpace(member.FirstName))
                throw new ArgumentException("First name is required.");
            if (string.IsNullOrWhiteSpace(member.LastName))
                throw new ArgumentException("Last name is required.");
        }

        private static Member ToModel(MemberRecord record)
        {
            string[] nameParts = (record.Name ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return new Member
            {
                MemberNumber = record.MemberNumber,
                FirstName = nameParts.Length > 0 ? nameParts[0] : string.Empty,
                LastName = nameParts.Length > 1 ? nameParts[nameParts.Length - 1] : string.Empty,
                Status = record.Status
            };
        }

        private static MemberRecord ToRecord(Member member)
        {
            return new MemberRecord
            {
                MemberNumber = member.MemberNumber.Trim(),
                Name = member.FullName,
                Status = string.IsNullOrWhiteSpace(member.Status) ? "Active" : member.Status
            };
        }
    }
}
