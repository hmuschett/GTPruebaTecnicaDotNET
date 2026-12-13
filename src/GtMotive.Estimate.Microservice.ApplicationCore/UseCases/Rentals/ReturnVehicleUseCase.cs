using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Closes a specific rental and preserves the original return time on retries.</summary>
    /// <param name="rentals">Rental repository.</param>
    /// <param name="unitOfWork">Transaction for loading and closing the rental.</param>
    /// <param name="clock">Clock for the return.</param>
    /// <param name="output">Recipient of the result.</param>
    public sealed class ReturnVehicleUseCase(
        IRentalRepository rentals,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        IRentalOutputPort output) : IUseCase<ReturnVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(ReturnVehicleInput input, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            if (input.RentalId == Guid.Empty)
            {
                throw new DomainException("A rental identifier is required.");
            }

            var found = await unitOfWork.ExecuteInTransactionAsync(() => CloseAsync(input.RentalId, cancellationToken), cancellationToken);
            if (!found)
            {
                output.NotFoundHandle("The rental does not exist.");
                return;
            }

            output.Returned();
        }

        private async Task<bool> CloseAsync(Guid rentalId, CancellationToken cancellationToken)
        {
            var rental = await rentals.FindAsync(rentalId, cancellationToken);
            if (rental is null)
            {
                return false;
            }

            if (rental.IsActive)
            {
                rental.Return(clock.GetUtcNow());
                await unitOfWork.Save(cancellationToken);
            }

            return true;
        }
    }
}
