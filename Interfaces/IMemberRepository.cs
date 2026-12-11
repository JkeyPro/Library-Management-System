using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IMemberRepository
    {
        void Add(Member member);
        List<Member> GetAll();
        Member GetById(int memberId);
        void Update(Member member);
        void Delete(int memberId);
    }
}
