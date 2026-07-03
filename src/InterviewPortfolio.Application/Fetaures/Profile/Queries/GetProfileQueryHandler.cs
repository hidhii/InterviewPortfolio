using InterviewPortfolio.Application.Fetaures.Profile.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Profile.Queries
{
    public class GetProfileQueryHandler
    : IRequestHandler<GetProfileQuery, ProfileDto>
    {
        public async Task<ProfileDto> Handle(
            GetProfileQuery request,
            CancellationToken cancellationToken)
        {
            // Temporary Hardcoded Response

            return await Task.FromResult(new ProfileDto
            {
                Id = Guid.NewGuid(),
                FullName = "Hidhayathulla A",
                ProfessionalTitle = "Senior .NET Full Stack Developer",
                Summary = "11+ years in Banking and Healthcare."
            });
        }
    }
}
