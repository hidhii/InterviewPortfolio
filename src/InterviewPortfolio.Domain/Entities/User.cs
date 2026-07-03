using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class User : BaseEntity
    {
        public string UserName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public string Role { get; private set; } = "Admin";

        public bool IsActive { get; private set; } = true;
    }
}
