using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Requests a vehicle for a person.</summary>
    /// <param name="VehicleId">Vehicle to rent.</param>
    /// <param name="PersonId">Stable identifier of the renter.</param>
    public sealed record RentVehicleInput(Guid VehicleId, Guid PersonId) : IUseCaseInput;
}
