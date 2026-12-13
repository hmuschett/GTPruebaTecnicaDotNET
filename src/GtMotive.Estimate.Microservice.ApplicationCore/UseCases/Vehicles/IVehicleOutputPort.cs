using System.Collections.Generic;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Reports the outcome of vehicle management operations.</summary>
    public interface IVehicleOutputPort : IOutputPortNotFound
    {
        /// <summary>Confirms registration.</summary>
        /// <param name="vehicle">Registered vehicle.</param>
        void Created(Vehicle vehicle);

        /// <summary>Reports a vehicle by identifier.</summary>
        /// <param name="vehicle">Requested vehicle.</param>
        void Found(Vehicle vehicle);

        /// <summary>Reports the current fleet.</summary>
        /// <param name="vehicles">Fleet in license plate order.</param>
        void Listed(IReadOnlyList<Vehicle> vehicles);

        /// <summary>Confirms an update or deletion.</summary>
        void Completed();
    }
}
