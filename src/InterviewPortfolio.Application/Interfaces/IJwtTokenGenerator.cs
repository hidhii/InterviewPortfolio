using InterviewPortfolio.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string Generate(User user);
    }
}
