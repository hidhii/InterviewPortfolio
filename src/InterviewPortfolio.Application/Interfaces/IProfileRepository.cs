using InterviewPortfolio.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Interfaces
{
    public interface IProfileRepository
    {
        Task<Profile?> GetAsync(
            CancellationToken cancellationToken);

        Task SaveAsync(
            Profile profile,
            CancellationToken cancellationToken);
    }
}
