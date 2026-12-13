using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>Deletes a vehicle without rental history.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="unitOfWork">Commit boundary.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class DeleteVehicleUseCase(
        IVehicleRepository vehicles,
        IUnitOfWork unitOfWork,
        IVehicleOutputPort output) : IUseCase<DeleteVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(DeleteVehicleInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            var vehicle = await vehicles.FindAsync(input.Id, cancellationToken);
            if (vehicle is null)
            {
                output.NotFoundHandle("The vehicle does not exist.");
                return;
            }

            vehicles.Remove(vehicle);
            await unitOfWork.Save(cancellationToken);
            output.Completed();
        }
    }
}
