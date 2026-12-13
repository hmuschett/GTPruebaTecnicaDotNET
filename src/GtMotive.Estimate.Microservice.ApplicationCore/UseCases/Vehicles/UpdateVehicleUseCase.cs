using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Replaces the details of an existing vehicle.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="unitOfWork">Commit boundary.</param>
    /// <param name="clock">Clock for the UTC fleet date.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class UpdateVehicleUseCase(
        IVehicleRepository vehicles,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        IVehicleOutputPort output) : IUseCase<UpdateVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(UpdateVehicleInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var vehicle = await vehicles.FindAsync(input.Id, cancellationToken);
            if (vehicle is null)
            {
                output.NotFoundHandle("The vehicle does not exist.");
                return;
            }

            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
            vehicle.ChangeDetails(input.LicensePlate, input.Brand, input.Model, input.ManufactureDate, today);
            await unitOfWork.Save(cancellationToken);
            output.Completed();
        }
    }
}
