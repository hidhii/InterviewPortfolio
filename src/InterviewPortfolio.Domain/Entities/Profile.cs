using InterviewPortfolio.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    /// <summary>
    /// Represents the professional identity of the portfolio owner.
    /// This is the central business entity of the application.
    /// </summary>
    public class Profile : BaseEntity
    {
        // Owner's full professional name.
        public string FullName { get; private set; }

        // Example:
        // Senior .NET Full Stack Developer
        public string ProfessionalTitle { get; private set; }

        // Short introduction shown on the landing page.
        public string Summary { get; private set; } = string.Empty;

        // Current city.
        public string Location { get; private set; } = string.Empty;

        // Recruiter contact email.
        public string Email { get; private set; } = string.Empty;

        // Optional phone number.
        public string PhoneNumber { get; private set; } = string.Empty;

        // Years of professional experience.
        public decimal YearsOfExperience { get; private set; }

        // Current availability.
        public bool IsAvailableForHire { get; private set; }

        public Profile(string fullName, string professionalTitle)
        {
            FullName = fullName;
            ProfessionalTitle = professionalTitle;
            IsAvailableForHire = true;
        }

        public void UpdateSummary(string summary) {
            Summary = summary;
        }
        public void UpdateProfessionalTitle(string professionalTitle)
        {
            ProfessionalTitle = professionalTitle;
        }
        public void MarkAvailableForHire()
        {
            IsAvailableForHire = true;
        }
        public void MarkUnAvailableForHire()
        {
            IsAvailableForHire = false;
        }
    }
}
