using System;
using System.Collections.Generic;
using System.Net.Mail;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class MemberService
    {
        private readonly IMemberRepository repository;

        public MemberService(IMemberRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public List<Member> GetAll() { AuthorizationGuard.Require("MEMBER_VIEW"); return repository.GetAll(); }
        public Member GetById(int memberId) { AuthorizationGuard.Require("MEMBER_VIEW"); return repository.GetById(memberId); }

        public List<Member> Search(string searchTerm)
        {
            AuthorizationGuard.Require("MEMBER_VIEW");
            return string.IsNullOrWhiteSpace(searchTerm) ? GetAll() : repository.Search(searchTerm.Trim());
        }

        public void Add(Member member)
        {
            AuthorizationGuard.Require("MEMBER_CREATE");
            Validate(member, false);
            repository.Add(member);
        }

        public void Update(Member member)
        {
            AuthorizationGuard.Require("MEMBER_UPDATE");
            Validate(member, true);
            repository.Update(member);
        }

        public void Deactivate(int memberId)
        {
            AuthorizationGuard.Require("MEMBER_DELETE");
            if (memberId <= 0) throw new ArgumentException("A valid member ID is required.");
            repository.Deactivate(memberId);
        }

        private static void Validate(Member member, bool updating)
        {
            if (member == null) throw new ArgumentNullException("member");
            if (updating && member.MemberId <= 0) throw new ArgumentException("A valid member ID is required.");
            if (string.IsNullOrWhiteSpace(member.MemberNumber)) throw new ArgumentException("Member number is required.");
            if (member.MemberNumber.Trim().Length > 50) throw new ArgumentException("Member number cannot exceed 50 characters.");
            if (string.IsNullOrWhiteSpace(member.FirstName)) throw new ArgumentException("First name is required.");
            if (string.IsNullOrWhiteSpace(member.LastName)) throw new ArgumentException("Last name is required.");
            if (string.IsNullOrWhiteSpace(member.MemberType)) throw new ArgumentException("Member type is required.");
            if (member.RegistrationDate == DateTime.MinValue) throw new ArgumentException("Registration date is required.");
            if (member.Status != "Active" && member.Status != "Inactive" && member.Status != "Suspended")
                throw new ArgumentException("Member status must be Active, Inactive, or Suspended.");
            if (!string.IsNullOrWhiteSpace(member.Email))
            {
                try { new MailAddress(member.Email.Trim()); }
                catch (FormatException) { throw new ArgumentException("Please enter a valid email address."); }
            }
        }
    }
}
