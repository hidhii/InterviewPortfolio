using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Skill : BaseEntity
    {

        // Example:
        // ASP.NET Core
        // Leadership
        // Azure
        public string Name { get; private set; } = string.Empty;

        // We'll replace this with an Enum later.
        public string Category { get; private set; } = string.Empty;

        // 1-100
        public int Proficiency { get; private set; }

        public bool IsFeatured { get; private set; }
    }
}
