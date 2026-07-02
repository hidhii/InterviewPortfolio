using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Experience : BaseEntity
    {
        public string CompanyName { get; private set; } = string.Empty;

        public string Role { get; private set; } = string.Empty;

        public string EmploymentType { get; private set; } = string.Empty;

        public string BusinessDomain { get; private set; } = string.Empty;

        public DateOnly StartDate { get; private set; }

        public DateOnly? EndDate { get; private set; }

        // True when this is your current employment.
        public bool IsCurrentEmployer { get; private set; }

        public string Description { get; private set; } = string.Empty;
    }
}
