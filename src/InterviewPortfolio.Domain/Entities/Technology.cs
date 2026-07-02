using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Technology : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string Version { get; private set; } = string.Empty;
    }
}
