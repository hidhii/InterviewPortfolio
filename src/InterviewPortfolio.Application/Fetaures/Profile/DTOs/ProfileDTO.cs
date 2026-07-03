using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Profile.DTOs
{
    public class ProfileDto
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string ProfessionalTitle { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public bool IsAvailableForHire { get; set; }
    }
}
