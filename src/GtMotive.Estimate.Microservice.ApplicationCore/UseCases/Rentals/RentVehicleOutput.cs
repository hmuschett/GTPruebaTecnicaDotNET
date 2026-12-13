using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Confirmation of a committed rental.</summary>
    /// <param name="RentalId">Identifier to use for the return.</param>
    /// <param name="VehicleId">Rented vehicle.</param>
    /// <param name="PersonId">Person who rented the vehicle.</param>
    /// <param name="RentedAtUtc">Start time in UTC.</param>
    public sealed record RentVehicleOutput(Guid RentalId, Guid VehicleId, Guid PersonId, DateTimeOffset RentedAtUtc) : IUseCaseOutput;
}
