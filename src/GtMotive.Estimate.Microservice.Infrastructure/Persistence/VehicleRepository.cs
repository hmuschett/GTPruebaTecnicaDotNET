using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence
{
    internal sealed class VehicleRepository(FleetDbContext context) : IVehicleRepository
    {
        public void Add(Vehicle vehicle) => context.Vehicles.Add(vehicle);

        public void Remove(Vehicle vehicle) => context.Vehicles.Remove(vehicle);

        public Task<Vehicle> FindAsync(Guid id, CancellationToken cancellationToken) =>
            context.Vehicles.SingleOrDefaultAsync(vehicle => vehicle.Id == id, cancellationToken);

        public async Task<IReadOnlyList<Vehicle>> ListAsync(DateOnly oldest, DateOnly newest, CancellationToken cancellationToken)
        {
            return await EligibleVehicles(oldest, newest)
                .OrderBy(vehicle => vehicle.LicensePlate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Vehicle>> ListAvailableAsync(DateOnly today, CancellationToken cancellationToken)
        {
            return await EligibleVehicles(Vehicle.OldestEligibleDate(today), today)
                .Where(vehicle => !context.Rentals.Any(rental => rental.VehicleId == vehicle.Id && rental.ReturnedAtUtc == null))
                .OrderBy(vehicle => vehicle.LicensePlate)
                .ToListAsync(cancellationToken);
        }

        private IQueryable<Vehicle> EligibleVehicles(DateOnly oldest, DateOnly newest) =>
            context.Vehicles.AsNoTracking()
                .Where(vehicle => vehicle.ManufactureDate >= oldest && vehicle.ManufactureDate <= newest);
    }
}
