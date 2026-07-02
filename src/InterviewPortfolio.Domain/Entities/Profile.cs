using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    public class Profile
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; } = String.Empty
        public string ProfessionalTitile { get; private set; } = String.Empty;
        public string Summary { get; private set; } = String.Empty;
    }
}
