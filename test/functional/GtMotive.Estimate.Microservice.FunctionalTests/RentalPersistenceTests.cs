using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests
{
    public sealed class RentalPersistenceTests : IAsyncLifetime
    {
        private static readonly DateTimeOffset Start = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);
        private static readonly DateOnly Today = DateOnly.FromDateTime(Start.UtcDateTime);
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        private readonly Vehicle _first = Vehicle.Create("AB123", "Seat", "Leon", Today.AddYears(-5), Today);
        private readonly Vehicle _second = Vehicle.Create("CD456", "Toyota", "Corolla", Today, Today);
        private readonly Guid _person = Guid.NewGuid();
        private readonly ServiceProvider _services;

        public RentalPersistenceTests()
        {
            var connection = new SqliteConnectionStringBuilder { DataSource = _path, Pooling = false };
            _services = new ServiceCollection().AddPersistence(connection.ToString()).BuildServiceProvider();
        }

        public async Task InitializeAsync()
        {
            // Exercise the same upgrade as an existing installation with vehicles.
            await using var scope = _services.CreateAsyncScope();
            var database = scope.ServiceProvider.GetRequiredService<FleetDbContext>().Database;
            await database.MigrateAsync("20261211000100_CreateVehicles");
            var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
            vehicles.Add(_first);
            vehicles.Add(_second);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save();
            await database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await _services.DisposeAsync();
            File.Delete(_path);
        }

        [Fact]
        public async Task UpgradeAndReturnPreserveHistoryAndReleaseBothKeys()
        {
            var rental = Rental.Open(_first, _person, Start);
            await SaveRentalAsync(rental);

            await using (var scope = _services.CreateAsyncScope())
            {
                var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
                var rentals = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
                Assert.Equal(_second.Id, Assert.Single(await vehicles.ListAvailableAsync(Today, CancellationToken.None)).Id);
                Assert.True(await rentals.HasActiveForPersonAsync(_person, CancellationToken.None));
                Assert.True(await rentals.HasActiveForVehicleAsync(_first.Id, CancellationToken.None));

                var active = await rentals.FindAsync(rental.Id, CancellationToken.None);
                Assert.Equal(Start, active.RentedAtUtc);
                active.Return(Start.AddHours(1));
                await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save();
            }

            await using (var scope = _services.CreateAsyncScope())
            {
                var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
                var rentals = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
                Assert.False(await rentals.HasActiveForPersonAsync(_person, CancellationToken.None));
                Assert.False(await rentals.HasActiveForVehicleAsync(_first.Id, CancellationToken.None));
                var available = await vehicles.ListAvailableAsync(Today, CancellationToken.None);
                Assert.Collection(
                    available,
                    vehicle => Assert.Equal(_first.Id, vehicle.Id),
                    vehicle => Assert.Equal(_second.Id, vehicle.Id));
                Assert.Equal(_second.Id, Assert.Single(await vehicles.ListAvailableAsync(Today.AddDays(1), CancellationToken.None)).Id);
            }

            await SaveRentalAsync(Rental.Open(_second, _person, Start.AddHours(2)));
            await SaveRentalAsync(Rental.Open(_first, Guid.NewGuid(), Start.AddHours(2)));

            await using var verification = _services.CreateAsyncScope();
            var history = verification.ServiceProvider.GetRequiredService<IRentalRepository>();
            var closed = await history.FindAsync(rental.Id, CancellationToken.None);
            Assert.Equal(Start.AddHours(1), closed.ReturnedAtUtc);
            Assert.Empty(await verification.ServiceProvider.GetRequiredService<IVehicleRepository>().ListAvailableAsync(Today, CancellationToken.None));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ConcurrentRentalsCannotSharePersonOrVehicle(bool samePerson)
        {
            var first = Rental.Open(_first, _person, Start);
            var second = samePerson
                ? Rental.Open(_second, _person, Start)
                : Rental.Open(_first, Guid.NewGuid(), Start);
            var startWrites = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var firstWrite = TrySaveAsync(first, startWrites.Task);
            var secondWrite = TrySaveAsync(second, startWrites.Task);
            startWrites.SetResult();

            var outcomes = await Task.WhenAll(firstWrite, secondWrite);
            Assert.Single(outcomes, succeeded => succeeded);
            await using var scope = _services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<FleetDbContext>();
            Assert.True((await context.Rentals.SingleAsync()).IsActive);
        }

        [Fact]
        public async Task StaleReturnCannotOverwriteAnEarlierReturn()
        {
            var rental = Rental.Open(_first, _person, Start);
            await SaveRentalAsync(rental);
            await using var scope = _services.CreateAsyncScope();
            await using var stale = _services.CreateAsyncScope();
            var first = await scope.ServiceProvider.GetRequiredService<IRentalRepository>().FindAsync(rental.Id, CancellationToken.None);
            var second = await stale.ServiceProvider.GetRequiredService<IRentalRepository>().FindAsync(rental.Id, CancellationToken.None);

            first.Return(Start.AddHours(1));
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save();
            second.Return(Start.AddHours(2));
            await Assert.ThrowsAsync<RentalConflictException>(() => stale.ServiceProvider.GetRequiredService<IUnitOfWork>().Save());

            await using var verification = _services.CreateAsyncScope();
            var stored = await verification.ServiceProvider.GetRequiredService<IRentalRepository>().FindAsync(rental.Id, CancellationToken.None);
            Assert.Equal(Start.AddHours(1), stored.ReturnedAtUtc);
        }

        [Fact]
        public async Task MissingVehiclePreventsRental()
        {
            var unsaved = Vehicle.Create("XY123", "Seat", "Leon", Today, Today);
            var rental = Rental.Open(unsaved, _person, Start);
            await Assert.ThrowsAsync<RentalConflictException>(() => SaveRentalAsync(rental));
        }

        [Fact]
        public async Task VehicleWithClosedRentalsCannotBeDeleted()
        {
            var rental = Rental.Open(_first, _person, Start);
            rental.Return(Start.AddHours(1));
            await SaveRentalAsync(rental);
            await using var scope = _services.CreateAsyncScope();
            var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
            vehicles.Remove(await vehicles.FindAsync(_first.Id, CancellationToken.None));

            await Assert.ThrowsAsync<VehicleConflictException>(() => scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save());
        }

        [Fact]
        public async Task FailureAfterSaveRollsBackRentalAndReleasesBothKeys()
        {
            await using (var scope = _services.CreateAsyncScope())
            {
                var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var rentals = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
                await Assert.ThrowsAsync<InvalidOperationException>(() => work.ExecuteInTransactionAsync<bool>(
                    async () =>
                    {
                        rentals.Add(Rental.Open(_first, _person, Start));
                        await work.Save();
                        throw new InvalidOperationException("Simulated failure before commit.");
                    },
                    CancellationToken.None));
            }

            await using var verification = _services.CreateAsyncScope();
            var database = verification.ServiceProvider.GetRequiredService<FleetDbContext>();
            Assert.False(await database.Rentals.AnyAsync());
            await SaveRentalAsync(Rental.Open(_first, _person, Start));
            Assert.True((await database.Rentals.SingleAsync()).IsActive);
        }

        private async Task SaveRentalAsync(Rental rental)
        {
            await using var scope = _services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IRentalRepository>().Add(rental);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save();
        }

        private async Task<bool> TrySaveAsync(Rental rental, Task startWrites)
        {
            await startWrites;
            try
            {
                await SaveRentalAsync(rental);
                return true;
            }
            catch (RentalConflictException)
            {
                return false;
            }
        }
    }
}
