using InterviewPortfolio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InterviewPortfolio.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Profile> Profiles => Set<Profile>();

        public DbSet<Experience> Experiences => Set<Experience>();

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<Contribution> Contributions => Set<Contribution>();

        public DbSet<Skill> Skills => Set<Skill>();

        public DbSet<Technology> Technologies => Set<Technology>();

        public DbSet<Certification> Certifications => Set<Certification>();

        public DbSet<Blog> Blogs => Set<Blog>();

        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

        public DbSet<SocialLink> SocialLinks => Set<SocialLink>();

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            
            base.OnModelCreating(modelBuilder);

        }
    }
}
