using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class ContactMessage : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Subject { get; private set; } = string.Empty;
        public string Message { get; private set; } = string.Empty;
        public DateTime? ReceivedDate { get; private set; }
        public string Status { get; private set; } = string.Empty;
    }
}
