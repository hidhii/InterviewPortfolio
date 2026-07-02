using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Entities
{
    /// <summary>
    /// Represents the professional identity of the portfolio owner.
    /// This is the central business entity of the application.
    /// </summary>
    public class Profile
    {
        // ==========================================================
        // WHY:
        // Every Entity should have an identity independent of the
        // database. Guid gives globally unique identifiers.
        // We'll discuss why Guid instead of int when we introduce EF Core.
        // ==========================================================
        public Guid Id { get; private set; }

        // Owner's full professional name.
        public string FullName { get; private set; } = string.Empty;

        // Example:
        // Senior .NET Full Stack Developer
        public string ProfessionalTitle { get; private set; } = string.Empty;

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
    }
}
