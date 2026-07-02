using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class SocialLink
    {
        public Guid Id { get; private set; }
        public string Platform { get; private set; } = string.Empty;
        public string Url { get; private set; } = string.Empty;
        public int DisplayOrder { get; private set; }
    }
}
