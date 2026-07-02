using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Domain.Common
{
    /// <summary>
    /// Base class for all domain entities.
    /// Provides a unique identity that is independent of the persistence layer.
    /// </summary>
    public abstract class BaseEntity
    {
        // ==========================================================
        // WHY:
        // Every business entity has an identity.
        // This identity belongs to the business, not the database.
        // ==========================================================
        public Guid Id { get; protected set; } = Guid.NewGuid();
    }
}
