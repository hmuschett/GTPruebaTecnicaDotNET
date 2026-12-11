using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence
{
    public sealed class FleetDbContext(DbContextOptions<FleetDbContext> options) : DbContext(options), IUnitOfWork
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();

        async Task<int> IUnitOfWork.Save()
        {
            try
            {
                return await SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException exception)
            {
                throw new VehicleConflictException("The vehicle changed or was removed before the operation completed.", exception);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
            {
                // LicensePlate is the only alternate unique index on Vehicles.
                throw new VehicleConflictException("A vehicle with this license plate already exists.", exception);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ArgumentNullException.ThrowIfNull(modelBuilder);
            base.OnModelCreating(modelBuilder);
            var vehicle = modelBuilder.Entity<Vehicle>();
            vehicle.ToTable("Vehicles");
            vehicle.HasKey(item => item.Id);
            vehicle.Property(item => item.Id).ValueGeneratedNever();
            vehicle.Property(item => item.LicensePlate).IsRequired().HasMaxLength(20);
            vehicle.Property(item => item.Brand).IsRequired().HasMaxLength(80);
            vehicle.Property(item => item.Model).IsRequired().HasMaxLength(80);
            vehicle.HasIndex(item => item.LicensePlate).IsUnique();
        }
    }
}
