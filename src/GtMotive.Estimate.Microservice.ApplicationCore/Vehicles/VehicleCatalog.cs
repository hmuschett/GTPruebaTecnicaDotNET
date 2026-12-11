using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Vehicles
{
    /// <summary>Application operations for registering and maintaining fleet vehicles.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="unitOfWork">Commit boundary for each write.</param>
    /// <param name="clock">Clock used for the fleet age rule.</param>
    public sealed class VehicleCatalog(IVehicleRepository vehicles, IUnitOfWork unitOfWork, TimeProvider clock)
    {
        private DateOnly Today => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        /// <summary>Registers and persists a new vehicle.</summary>
        /// <param name="licensePlate">Vehicle registration plate.</param>
        /// <param name="brand">Vehicle manufacturer.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Date on which the vehicle was manufactured.</param>
        /// <returns>The new vehicle.</returns>
        public async Task<Vehicle> CreateAsync(string licensePlate, string brand, string model, DateOnly manufactureDate)
        {
            var vehicle = Vehicle.Create(licensePlate, brand, model, manufactureDate, Today);
            vehicles.Add(vehicle);
            await unitOfWork.Save();
            return vehicle;
        }

        /// <summary>Finds a vehicle for inspection or maintenance.</summary>
        /// <param name="id">Permanent vehicle identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The vehicle, or null if absent.</returns>
        public Task<Vehicle> FindAsync(Guid id, CancellationToken cancellationToken) => vehicles.FindAsync(id, cancellationToken);

        /// <summary>Lists the vehicles that satisfy the fleet age policy today.</summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The current fleet.</returns>
        public Task<IReadOnlyList<Vehicle>> ListAsync(CancellationToken cancellationToken)
        {
            var today = Today;
            return vehicles.ListAsync(Vehicle.OldestEligibleDate(today), today, cancellationToken);
        }

        /// <summary>Replaces editable details and reports whether the vehicle exists.</summary>
        /// <param name="id">Permanent vehicle identifier.</param>
        /// <param name="licensePlate">Vehicle registration plate.</param>
        /// <param name="brand">Vehicle manufacturer.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Date on which the vehicle was manufactured.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>True if updated.</returns>
        public async Task<bool> UpdateAsync(Guid id, string licensePlate, string brand, string model, DateOnly manufactureDate, CancellationToken cancellationToken)
        {
            var vehicle = await vehicles.FindAsync(id, cancellationToken);
            if (vehicle is null)
            {
                return false;
            }

            vehicle.ChangeDetails(licensePlate, brand, model, manufactureDate, Today);
            await unitOfWork.Save();
            return true;
        }

        /// <summary>Deletes an existing vehicle and reports whether it existed.</summary>
        /// <param name="id">Permanent vehicle identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>True if deleted.</returns>
        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var vehicle = await vehicles.FindAsync(id, cancellationToken);
            if (vehicle is null)
            {
                return false;
            }

            vehicles.Remove(vehicle);
            await unitOfWork.Save();
            return true;
        }
    }
}
