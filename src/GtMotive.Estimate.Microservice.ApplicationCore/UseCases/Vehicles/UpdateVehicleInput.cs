using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Input for <see cref="UpdateVehicleUseCase"/>.</summary>
    /// <param name="Id">Vehicle identifier.</param>
    /// <param name="LicensePlate">Registration plate.</param>
    /// <param name="Brand">Manufacturer.</param>
    /// <param name="Model">Model name.</param>
    /// <param name="ManufactureDate">Manufacturing date.</param>
    public sealed record UpdateVehicleInput(Guid Id, string LicensePlate, string Brand, string Model, DateOnly ManufactureDate) : IUseCaseInput;
}
