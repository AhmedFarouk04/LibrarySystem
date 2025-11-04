using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IMemberService
    {
        void AddMember(Member member);
        bool RemoveMember(int memberId);
        bool UpdateMemberContact(int memberId, string email, string phone);
        Member? GetMemberById(int memberId);
        IEnumerable<Member> ListAllMembers();
        IEnumerable<Member> SearchMembers(string keyword);
        void AssignRole(int memberId, UserRole role);
    }
}
