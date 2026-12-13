using System;
using System.Threading;
using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>Storage operations for rentals in the current unit of work.</summary>
    public interface IRentalRepository
    {
        /// <summary>Stages a new rental.</summary>
        /// <param name="rental">Rental to persist.</param>
        void Add(Rental rental);

        /// <summary>Loads a rental for inspection or return, including closed rentals.</summary>
        /// <param name="id">Permanent rental identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The rental, or null if absent.</returns>
        Task<Rental> FindAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>Checks whether the person has an open rental.</summary>
        /// <param name="personId">Identifier of the person.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>True if the person has an open rental.</returns>
        Task<bool> HasActiveForPersonAsync(Guid personId, CancellationToken cancellationToken);

        /// <summary>Checks whether the vehicle is currently rented.</summary>
        /// <param name="vehicleId">Permanent vehicle identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>True if the vehicle has an open rental.</returns>
        Task<bool> HasActiveForVehicleAsync(Guid vehicleId, CancellationToken cancellationToken);
    }
}
