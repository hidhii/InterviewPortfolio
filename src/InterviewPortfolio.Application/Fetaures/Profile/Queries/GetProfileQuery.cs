using InterviewPortfolio.Application.Fetaures.Profile.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Profile.Queries
{
    public record GetProfileQuery()
    : IRequest<ProfileDto>;
}
