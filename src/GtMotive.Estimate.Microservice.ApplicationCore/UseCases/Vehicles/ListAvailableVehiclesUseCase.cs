using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Queries the current fleet excluding vehicles with open rentals.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="clock">Clock for the UTC fleet date.</param>
    /// <param name="output">Recipient of the available vehicles.</param>
    public sealed class ListAvailableVehiclesUseCase(
        IVehicleRepository vehicles,
        TimeProvider clock,
        IOutputPortStandard<ListAvailableVehiclesOutput> output) : IUseCase<ListAvailableVehiclesInput>
    {
        /// <inheritdoc />
        public async Task Execute(ListAvailableVehiclesInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
            var available = await vehicles.ListAvailableAsync(today, cancellationToken);
            output.StandardHandle(new ListAvailableVehiclesOutput(available));
        }
    }
}
