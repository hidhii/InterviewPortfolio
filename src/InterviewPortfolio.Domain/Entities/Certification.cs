using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Certification
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Provider { get; private set; } = string.Empty;
        public DateTime? IssueDate { get; private set; }
        public DateTime? ExpiryDate { get; private set; }
        public string CredentialUrl { get; private set; } = string.Empty;
    }
}
