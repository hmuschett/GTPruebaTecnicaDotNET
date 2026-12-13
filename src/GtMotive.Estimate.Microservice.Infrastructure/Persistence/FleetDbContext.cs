using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence
{
    public sealed class FleetDbContext(DbContextOptions<FleetDbContext> options) : DbContext(options), IUnitOfWork
    {
        private const int SqliteConstraintUnique = 2067;
        private const int SqliteConstraintForeignKey = 787;
        private const int SqliteConstraintTrigger = 1811;

        public DbSet<Vehicle> Vehicles => Set<Vehicle>();

        public DbSet<Rental> Rentals => Set<Rental>();

        async Task<T> IUnitOfWork.ExecuteInTransactionAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(operation);
            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            var result = await operation();
            await transaction.CommitAsync(cancellationToken);
            return result;
        }

        async Task<int> IUnitOfWork.Save(CancellationToken cancellationToken)
        {
            try
            {
                return await SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                if (exception.Entries.Any(entry => entry.Entity is Rental))
                {
                    throw new RentalConflictException("The rental was changed before the operation completed.", exception);
                }

                throw new VehicleConflictException("The vehicle changed or was removed before the operation completed.", exception);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintUnique })
            {
                if (exception.Entries.Any(entry => entry.Entity is Rental))
                {
                    throw new RentalConflictException("The person or vehicle already has an active rental.", exception);
                }

                throw new VehicleConflictException("A vehicle with this license plate already exists.", exception);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintForeignKey } &&
                exception.Entries.Any(entry => entry.Entity is Rental))
            {
                throw new RentalConflictException("The vehicle no longer exists.", exception);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintForeignKey or SqliteConstraintTrigger } &&
                exception.Entries.Any(entry => entry.Entity is Vehicle && entry.State == EntityState.Deleted))
            {
                // SQLite enforces ON DELETE RESTRICT with a trigger.
                throw new VehicleConflictException("A vehicle with rental history cannot be deleted.", exception);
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

            var rental = modelBuilder.Entity<Rental>();
            rental.ToTable("Rentals", table => table.HasCheckConstraint(
                "CK_Rentals_ReturnTime",
                "ReturnedAtUtc IS NULL OR ReturnedAtUtc >= RentedAtUtc"));
            rental.HasKey(item => item.Id);
            rental.Property(item => item.Id).ValueGeneratedNever();
            rental.HasOne<Vehicle>().WithMany().HasForeignKey(item => item.VehicleId).OnDelete(DeleteBehavior.Restrict);

            // UTC ticks preserve precision and let SQLite compare timestamps numerically.
            var utcTicks = new ValueConverter<DateTimeOffset, long>(
                instant => instant.UtcTicks,
                ticks => new DateTimeOffset(ticks, TimeSpan.Zero));
            rental.Property(item => item.RentedAtUtc).HasConversion(utcTicks);
            rental.Property(item => item.ReturnedAtUtc).HasConversion(utcTicks).IsConcurrencyToken();
            rental.HasIndex(item => item.PersonId).IsUnique().HasFilter("ReturnedAtUtc IS NULL");
            rental.HasIndex(item => item.VehicleId).IsUnique().HasFilter("ReturnedAtUtc IS NULL");
        }
    }
}
