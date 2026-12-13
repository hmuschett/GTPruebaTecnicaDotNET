using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Opens a rental after checking the person and the vehicle in one transaction.</summary>
    /// <param name="vehicles">Fleet repository.</param>
    /// <param name="rentals">Rental repository.</param>
    /// <param name="unitOfWork">Transaction shared by both repositories.</param>
    /// <param name="clock">Clock for the rental start and vehicle age.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class RentVehicleUseCase(
        IVehicleRepository vehicles,
        IRentalRepository rentals,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        IRentalOutputPort output) : IUseCase<RentVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(RentVehicleInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            if (input.VehicleId == Guid.Empty || input.PersonId == Guid.Empty)
            {
                throw new DomainException("Both vehicle and person identifiers are required.");
            }

            var rental = await unitOfWork.ExecuteInTransactionAsync(() => OpenAsync(input, cancellationToken), cancellationToken);
            if (rental is null)
            {
                output.NotFoundHandle("The vehicle does not exist.");
                return;
            }

            output.StandardHandle(new RentVehicleOutput(rental.Id, rental.VehicleId, rental.PersonId, rental.RentedAtUtc));
        }

        private async Task<Rental> OpenAsync(RentVehicleInput input, CancellationToken cancellationToken)
        {
            var vehicle = await vehicles.FindAsync(input.VehicleId, cancellationToken);
            if (vehicle is null)
            {
                return null;
            }

            if (await rentals.HasActiveForPersonAsync(input.PersonId, cancellationToken))
            {
                throw new RentalConflictException("The person already has an active rental.");
            }

            if (await rentals.HasActiveForVehicleAsync(input.VehicleId, cancellationToken))
            {
                throw new RentalConflictException("The vehicle is already rented.");
            }

            var rental = Rental.Open(vehicle, input.PersonId, clock.GetUtcNow());
            rentals.Add(rental);
            await unitOfWork.Save(cancellationToken);
            return rental;
        }
    }
}
