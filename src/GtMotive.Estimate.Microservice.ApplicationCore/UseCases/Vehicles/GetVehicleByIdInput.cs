using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Input for <see cref="GetVehicleByIdUseCase"/>.</summary>
    /// <param name="Id">Vehicle identifier.</param>
    public sealed record GetVehicleByIdInput(Guid Id) : IUseCaseInput;
}
