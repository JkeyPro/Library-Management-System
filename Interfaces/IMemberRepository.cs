using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IMemberRepository
    {
        List<Member> GetAll();
        Member GetById(int memberId);
        List<Member> Search(string searchTerm);
        void Add(Member member);
        void Update(Member member);
        void Deactivate(int memberId);
    }
}
