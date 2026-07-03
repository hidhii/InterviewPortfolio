using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Contribution : BaseEntity
    {
        // Short title displayed in the UI.
        public string Title { get; private set; } = string.Empty;

        // Detailed explanation of the work.
        public string Description { get; private set; } = string.Empty;

        // Business impact.
        // Example:
        // Reduced page load time by 40%.
        // Upgraded Angular from v5 to v16.
        public string Outcome { get; private set; } = string.Empty;

        // Indicates whether this contribution
        // should be highlighted.
        public bool IsFeatured { get; private set; }
    }
}
