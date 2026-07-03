using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class User : BaseEntity
    {
        private User()
        {
            // Required by EF Core
        }

        public User(
            string userName,
            string email,
            string passwordHash,
            string role)
        {
            UserName = userName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            IsActive = true;
        }

        public string UserName { get; private set; }

        public string Email { get; private set; }

        public string PasswordHash { get; private set; }

        public string Role { get; private set; }

        public bool IsActive { get; private set; }

        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
