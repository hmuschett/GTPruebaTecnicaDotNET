using System;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>A vehicle rental, including its original return time once closed.</summary>
    public sealed class Rental
    {
        private Rental()
        {
        }

        /// <summary>Gets the permanent rental identifier.</summary>
        public Guid Id { get; private set; }

        /// <summary>Gets the identifier of the rented vehicle.</summary>
        public Guid VehicleId { get; private set; }

        /// <summary>Gets the stable identifier of the person renting the vehicle.</summary>
        public Guid PersonId { get; private set; }

        /// <summary>Gets the instant at which the rental started, in UTC.</summary>
        public DateTimeOffset RentedAtUtc { get; private set; }

        /// <summary>Gets the first return time in UTC, or null while the rental is active.</summary>
        public DateTimeOffset? ReturnedAtUtc { get; private set; }

        /// <summary>Gets a value indicating whether the vehicle is still rented.</summary>
        public bool IsActive => ReturnedAtUtc is null;

        /// <summary>Opens a rental if the vehicle is eligible on the UTC start date.</summary>
        /// <param name="vehicle">Vehicle selected for the rental.</param>
        /// <param name="personId">Identifier of the person renting the vehicle.</param>
        /// <param name="rentedAt">Instant supplied by the application clock.</param>
        /// <returns>The new active rental.</returns>
        public static Rental Open(Vehicle vehicle, Guid personId, DateTimeOffset rentedAt)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            if (personId == Guid.Empty)
            {
                throw new DomainException("A person identifier is required.");
            }

            vehicle.EnsureEligibleOn(DateOnly.FromDateTime(rentedAt.UtcDateTime));
            return new Rental
            {
                Id = Guid.NewGuid(),
                VehicleId = vehicle.Id,
                PersonId = personId,
                RentedAtUtc = rentedAt.ToUniversalTime(),
            };
        }

        /// <summary>Closes this rental once, preserving its original return time on retries.</summary>
        /// <param name="returnedAt">Instant supplied by the application clock.</param>
        public void Return(DateTimeOffset returnedAt)
        {
            if (!IsActive)
            {
                return;
            }

            if (returnedAt < RentedAtUtc)
            {
                throw new DomainException("The return time cannot precede the start of the rental.");
            }

            ReturnedAtUtc = returnedAt.ToUniversalTime();
        }
    }
}
