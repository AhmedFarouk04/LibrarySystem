using System;

namespace LibraryManagementSystem.Entities
{
   
    public class Member
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public DateTime MembershipDate { get; private set; }
        public int LibraryId { get; private set; }
        public UserRole Role { get; private set; }

        public Member(int id, string name, string email, string phone, int libraryId, UserRole role = UserRole.Member)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Member name cannot be empty.");

            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
            LibraryId = libraryId;
            MembershipDate = DateTime.Now;
            Role = role;
        }

        public void UpdateContact(string email, string phone)
        {
            if (!string.IsNullOrWhiteSpace(email))
                Email = email;
            if (!string.IsNullOrWhiteSpace(phone))
                Phone = phone;
        }

        public void AssignRole(UserRole role)
        {
            Role = role;
        }

        public string GetMemberInfo()
        {
            return $"[{Role}] {Name} - Email: {Email}, Joined: {MembershipDate:d}";
        }
    }
}
