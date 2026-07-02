using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Project : BaseEntity
    {

        public string Title { get; private set; } = string.Empty;

        public string Client { get; private set; } = string.Empty;

        public string BusinessDomain { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public string Architecture { get; private set; } = string.Empty;

        public bool IsFeatured { get; private set; }

        public DateOnly StartDate { get; private set; }

        public DateOnly? EndDate { get; private set; }
    }
}
