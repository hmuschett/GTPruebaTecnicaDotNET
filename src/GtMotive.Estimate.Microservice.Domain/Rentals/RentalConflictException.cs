using System;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>A rental could not be saved because its state conflicts with another write.</summary>
    public sealed class RentalConflictException : DomainException
    {
        /// <summary>Initializes a new instance of the <see cref="RentalConflictException"/> class.</summary>
        public RentalConflictException()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="RentalConflictException"/> class.</summary>
        /// <param name="message">Description of the conflict.</param>
        public RentalConflictException(string message)
            : base(message)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="RentalConflictException"/> class.</summary>
        /// <param name="message">Description of the conflict.</param>
        /// <param name="innerException">Cause of the conflict.</param>
        public RentalConflictException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
