using System;
using System.ComponentModel.DataAnnotations;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Api.Vehicles.Contract
{
    /// <summary>A vehicle in the fleet.</summary>
    public sealed record VehicleResponse(
        [property: Required] Guid Id,
        [property: Required] string LicensePlate,
        [property: Required] string Brand,
        [property: Required] string Model,
        [property: Required] DateOnly ManufactureDate)
    {
        internal static VehicleResponse From(Vehicle vehicle) =>
            new(vehicle.Id, vehicle.LicensePlate, vehicle.Brand, vehicle.Model, vehicle.ManufactureDate);
    }
}
