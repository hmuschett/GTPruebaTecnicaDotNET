using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.Rentals.Contract
{
    /// <summary>Confirmation of a vehicle rental.</summary>
    public sealed record RentVehicleResponse(
        [property: Required] Guid RentalId,
        [property: Required] Guid VehicleId,
        [property: Required] Guid PersonId,
        [property: Required] DateTimeOffset RentedAtUtc);
}
