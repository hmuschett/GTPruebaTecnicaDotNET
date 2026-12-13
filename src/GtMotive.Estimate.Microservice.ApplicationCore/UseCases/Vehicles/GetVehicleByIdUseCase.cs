using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Finds a vehicle, including those outside the current fleet.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class GetVehicleByIdUseCase(
        IVehicleRepository vehicles,
        IVehicleOutputPort output) : IUseCase<GetVehicleByIdInput>
    {
        /// <inheritdoc />
        public async Task Execute(GetVehicleByIdInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var vehicle = await vehicles.FindAsync(input.Id, cancellationToken);
            if (vehicle is null)
            {
                output.NotFoundHandle("The vehicle does not exist.");
                return;
            }

            output.Found(vehicle);
        }
    }
}
