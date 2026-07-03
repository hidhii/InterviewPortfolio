using InterviewPortfolio.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken);
    }
}
