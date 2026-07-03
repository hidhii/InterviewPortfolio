using InterviewPortfolio.Application.Interfaces;
using InterviewPortfolio.Domain.Entities;
using InterviewPortfolio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Infrastructure.Persistence.Repositories
{
    public class ProfileRepository
    : IProfileRepository
    {
        private readonly ApplicationDbContext _db;

        public ProfileRepository(
            ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Profile?> GetAsync(
            CancellationToken cancellationToken)
        {
            return await _db.Profiles.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task SaveAsync(
            Profile profile,
            CancellationToken cancellationToken)
        {
            _db.Update(profile);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
