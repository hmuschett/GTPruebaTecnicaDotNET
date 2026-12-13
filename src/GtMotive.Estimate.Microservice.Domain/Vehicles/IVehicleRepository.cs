using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>Storage operations for fleet vehicles in the current unit of work.</summary>
    public interface IVehicleRepository
    {
        /// <summary>Stages a new vehicle.</summary>
        /// <param name="vehicle">Vehicle to persist.</param>
        void Add(Vehicle vehicle);

        /// <summary>Stages the removal of a registered vehicle.</summary>
        /// <param name="vehicle">Vehicle to persist.</param>
        void Remove(Vehicle vehicle);

        /// <summary>Finds a vehicle by its permanent identifier.</summary>
        /// <param name="id">Permanent vehicle identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The vehicle, or null if absent.</returns>
        Task<Vehicle> FindAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>Lists vehicles within an inclusive manufacturing date range.</summary>
        /// <param name="oldest">Earliest eligible manufacturing date.</param>
        /// <param name="newest">Latest eligible manufacturing date.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The matching fleet vehicles.</returns>
        Task<IReadOnlyList<Vehicle>> ListAsync(DateOnly oldest, DateOnly newest, CancellationToken cancellationToken);

        /// <summary>Lists eligible vehicles without open rentals.</summary>
        /// <param name="today">UTC date used to evaluate the age policy.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Available vehicles ordered by license plate.</returns>
        Task<IReadOnlyList<Vehicle>> ListAvailableAsync(DateOnly today, CancellationToken cancellationToken);
    }
}
