using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using Microsoft.EntityFrameworkCore;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence
{
    internal sealed class RentalRepository(FleetDbContext context) : IRentalRepository
    {
        public void Add(Rental rental) => context.Rentals.Add(rental);

        public Task<Rental> FindAsync(Guid id, CancellationToken cancellationToken) =>
            context.Rentals.SingleOrDefaultAsync(rental => rental.Id == id, cancellationToken);

        public Task<bool> HasActiveForPersonAsync(Guid personId, CancellationToken cancellationToken) =>
            context.Rentals.AnyAsync(rental => rental.PersonId == personId && rental.ReturnedAtUtc == null, cancellationToken);

        public Task<bool> HasActiveForVehicleAsync(Guid vehicleId, CancellationToken cancellationToken) =>
            context.Rentals.AnyAsync(rental => rental.VehicleId == vehicleId && rental.ReturnedAtUtc == null, cancellationToken);
    }
}
