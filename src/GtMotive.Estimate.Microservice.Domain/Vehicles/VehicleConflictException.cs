using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>A write conflicted with the current fleet state.</summary>
    public sealed class VehicleConflictException : DomainException
    {
        /// <summary>Initializes a new instance of the <see cref="VehicleConflictException"/> class.</summary>
        public VehicleConflictException()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="VehicleConflictException"/> class.</summary>
        /// <param name="message">Description of the conflict.</param>
        public VehicleConflictException(string message)
            : base(message)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="VehicleConflictException"/> class.</summary>
        /// <param name="message">Description of the conflict.</param>
        /// <param name="innerException">Cause of the conflict.</param>
        public VehicleConflictException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
