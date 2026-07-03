using InterviewPortfolio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Infrastructure.Persistence.Configurations
{
    public class ProfileConfiguration
    : IEntityTypeConfiguration<Profile>
    {
        public void Configure(
            EntityTypeBuilder<Profile> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FullName)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(x => x.ProfessionalTitle)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(x => x.Summary)
                   .HasMaxLength(2000);
        }
    }
}
