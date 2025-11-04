using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly List<Member> _members;

        public MemberService()
        {
            _members = new List<Member>();
        }

        public void AddMember(Member member)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member));

            if (_members.Any(m => m.Id == member.Id))
                throw new InvalidOperationException("Member with the same ID already exists.");

            _members.Add(member);
        }

        public bool RemoveMember(int memberId)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
                return false;

            _members.Remove(member);
            return true;
        }

        public bool UpdateMemberContact(int memberId, string email, string phone)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
                return false;

            member.UpdateContact(email, phone);
            return true;
        }

        public Member? GetMemberById(int memberId)
        {
            return _members.FirstOrDefault(m => m.Id == memberId);
        }

        public IEnumerable<Member> ListAllMembers()
        {
            return _members;
        }

        public IEnumerable<Member> SearchMembers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Enumerable.Empty<Member>();

            keyword = keyword.ToLower();

            return _members.Where(m =>
                m.Name.ToLower().Contains(keyword) ||
                m.Email.ToLower().Contains(keyword) ||
                m.Phone.ToLower().Contains(keyword) ||
                m.Role.ToString().ToLower().Contains(keyword));
        }

        public void AssignRole(int memberId, UserRole role)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
                throw new InvalidOperationException("Member not found.");

            member.AssignRole(role);
        }
    }
}
