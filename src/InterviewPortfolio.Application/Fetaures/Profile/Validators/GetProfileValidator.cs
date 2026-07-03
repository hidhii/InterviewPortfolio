using FluentValidation;
using InterviewPortfolio.Application.Fetaures.Profile.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Profile.Validators
{
    public class GetProfileValidator
    : AbstractValidator<GetProfileQuery>
    {
        public GetProfileValidator()
        {
            // Empty for now.
        }
    }
}
