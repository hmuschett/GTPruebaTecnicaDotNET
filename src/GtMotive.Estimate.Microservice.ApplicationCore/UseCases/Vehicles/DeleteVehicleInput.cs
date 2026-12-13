using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Input for <see cref="DeleteVehicleUseCase"/>.</summary>
    /// <param name="Id">Vehicle identifier.</param>
    public sealed record DeleteVehicleInput(Guid Id) : IUseCaseInput;
}
