using System.Collections.Generic;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Available vehicles in license plate order.</summary>
    /// <param name="Vehicles">Eligible vehicles with no active rental.</param>
    public sealed record ListAvailableVehiclesOutput(IReadOnlyList<Vehicle> Vehicles) : IUseCaseOutput;
}
