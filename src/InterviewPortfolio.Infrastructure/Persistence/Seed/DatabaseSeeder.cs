using Microsoft.EntityFrameworkCore;
using InterviewPortfolio.Domain.Entities;
using InterviewPortfolio.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Infrastructure.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (await context.Users.AnyAsync())
                return;

            var user = new User(
                "admin",
                "admin@portfolio.com",
                BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                "Admin");

            context.Users.Add(user);

            await context.SaveChangesAsync();
        }
    }
}
