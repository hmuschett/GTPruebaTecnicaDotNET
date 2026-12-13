using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Lists the current fleet including rented vehicles.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="clock">Clock for the UTC fleet date.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class ListVehiclesUseCase(
        IVehicleRepository vehicles,
        TimeProvider clock,
        IVehicleOutputPort output) : IUseCase<ListVehiclesInput>
    {
        /// <inheritdoc />
        public async Task Execute(ListVehiclesInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
            var fleet = await vehicles.ListAsync(Vehicle.OldestEligibleDate(today), today, cancellationToken);
            output.Listed(fleet);
        }
    }
}
