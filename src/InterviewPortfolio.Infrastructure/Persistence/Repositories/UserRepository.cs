using InterviewPortfolio.Application.Interfaces;
using InterviewPortfolio.Domain.Entities;
using InterviewPortfolio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Users
                .FirstOrDefaultAsync(
                    x => x.UserName == userName,
                    cancellationToken);
        }
    }
}
