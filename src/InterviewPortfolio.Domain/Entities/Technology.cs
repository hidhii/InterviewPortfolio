using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Technology
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Version { get; private set; } = string.Empty;
    }
}
