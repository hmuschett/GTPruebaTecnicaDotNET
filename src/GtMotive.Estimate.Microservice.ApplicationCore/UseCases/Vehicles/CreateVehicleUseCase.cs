using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Registers an eligible vehicle.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="unitOfWork">Commit boundary.</param>
    /// <param name="clock">Clock for the UTC fleet date.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class CreateVehicleUseCase(
        IVehicleRepository vehicles,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        IVehicleOutputPort output) : IUseCase<CreateVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(CreateVehicleInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
            var vehicle = Vehicle.Create(input.LicensePlate, input.Brand, input.Model, input.ManufactureDate, today);
            vehicles.Add(vehicle);
            await unitOfWork.Save(cancellationToken);
            output.Created(vehicle);
        }
    }
}
