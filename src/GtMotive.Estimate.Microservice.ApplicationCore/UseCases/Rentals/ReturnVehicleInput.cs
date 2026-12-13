using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Identifies the contract to close independently of any later rentals.</summary>
    /// <param name="RentalId">Identifier received when the rental was opened.</param>
    public sealed record ReturnVehicleInput(Guid RentalId) : IUseCaseInput;
}
