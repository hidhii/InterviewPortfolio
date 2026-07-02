using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class SocialLink : BaseEntity
    {        
        public string Platform { get; private set; } = string.Empty;
        public string Url { get; private set; } = string.Empty;
        public int DisplayOrder { get; private set; }
    }
}
