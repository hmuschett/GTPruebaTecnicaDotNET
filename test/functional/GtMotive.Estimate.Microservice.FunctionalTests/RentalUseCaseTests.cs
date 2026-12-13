using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Domain;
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
    public sealed class RentalUseCaseTests : IAsyncLifetime
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        private readonly TestClock _clock = new();
        private readonly Guid _person = Guid.NewGuid();
        private readonly ServiceProvider _services;
        private Guid _first;
        private Guid _second;

        public RentalUseCaseTests()
        {
            var connection = new SqliteConnectionStringBuilder { DataSource = _path, Pooling = false };
            var services = new ServiceCollection();
            services.AddUseCases();
            services.AddPersistence(connection.ToString());
            services.AddSingleton<TimeProvider>(_clock);
            services.AddScoped<Output>();
            services.AddScoped<IRentalOutputPort>(provider => provider.GetRequiredService<Output>());
            services.AddScoped<IOutputPortStandard<ListAvailableVehiclesOutput>>(provider => provider.GetRequiredService<Output>());
            _services = services.BuildServiceProvider();
        }

        public async Task InitializeAsync()
        {
            await using var scope = _services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<FleetDbContext>().Database.MigrateAsync();
            var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
            var today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
            var first = Vehicle.Create("AB123", "Seat", "Leon", today.AddYears(-5), today);
            var second = Vehicle.Create("CD456", "Toyota", "Corolla", today, today);
            vehicles.Add(first);
            vehicles.Add(second);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Save();
            _first = first.Id;
            _second = second.Id;
        }

        public async Task DisposeAsync()
        {
            await _services.DisposeAsync();
            File.Delete(_path);
        }

        [Fact]
        public async Task ConflictsAndReturnRetriesPreserveTheCorrectContract()
        {
            var start = _clock.GetUtcNow();
            var rental = (await ExecuteAsync(new RentVehicleInput(_first, _person))).Created;
            Assert.Equal(_first, rental.VehicleId);
            Assert.Equal(_person, rental.PersonId);
            Assert.Equal(start, rental.RentedAtUtc);
            Assert.Equal(_second, Assert.Single((await ExecuteAsync(new ListAvailableVehiclesInput())).Available.Vehicles).Id);

            await Assert.ThrowsAsync<RentalConflictException>(() => ExecuteAsync(new RentVehicleInput(_second, _person)));
            await Assert.ThrowsAsync<RentalConflictException>(() => ExecuteAsync(new RentVehicleInput(_first, Guid.NewGuid())));

            _clock.Now = start.AddHours(1);
            var close = new ReturnVehicleInput(rental.RentalId);
            Assert.True((await ExecuteAsync(close)).Closed);
            var next = (await ExecuteAsync(new RentVehicleInput(_first, _person))).Created;
            _clock.Now = start.AddHours(2);
            Assert.True((await ExecuteAsync(close)).Closed);

            await using var scope = _services.CreateAsyncScope();
            var rentals = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
            var original = await rentals.FindAsync(rental.RentalId, CancellationToken.None);
            Assert.Equal(start.AddHours(1), original.ReturnedAtUtc);
            Assert.True((await rentals.FindAsync(next.RentalId, CancellationToken.None)).IsActive);
        }

        [Fact]
        public async Task VehicleThatAgesOutCanBeReturnedButCannotBeRentedAgain()
        {
            var rental = (await ExecuteAsync(new RentVehicleInput(_first, _person))).Created;
            _clock.Now = _clock.Now.AddDays(1);
            Assert.True((await ExecuteAsync(new ReturnVehicleInput(rental.RentalId))).Closed);
            await Assert.ThrowsAsync<DomainException>(() => ExecuteAsync(new RentVehicleInput(_first, _person)));
            var available = (await ExecuteAsync(new ListAvailableVehiclesInput())).Available;
            Assert.Equal(_second, Assert.Single(available.Vehicles).Id);
        }

        [Fact]
        public async Task UnknownVehicleAndRentalReachNotFoundPort()
        {
            Assert.True((await ExecuteAsync(new RentVehicleInput(Guid.NewGuid(), _person))).Missing);
            Assert.True((await ExecuteAsync(new ReturnVehicleInput(Guid.NewGuid()))).Missing);
        }

        [Fact]
        public async Task RejectedSecondRentalLeavesOtherVehicleAvailableToAnotherPerson()
        {
            var first = (await ExecuteAsync(new RentVehicleInput(_first, _person))).Created;
            await Assert.ThrowsAsync<RentalConflictException>(() => ExecuteAsync(new RentVehicleInput(_second, _person)));
            var second = (await ExecuteAsync(new RentVehicleInput(_second, Guid.NewGuid()))).Created;
            Assert.Empty((await ExecuteAsync(new ListAvailableVehiclesInput())).Available.Vehicles);

            await ExecuteAsync(new ReturnVehicleInput(first.RentalId));
            Assert.Equal(_first, Assert.Single((await ExecuteAsync(new ListAvailableVehiclesInput())).Available.Vehicles).Id);
            await ExecuteAsync(new ReturnVehicleInput(second.RentalId));
            var next = (await ExecuteAsync(new RentVehicleInput(_second, _person))).Created;
            Assert.Equal(_person, next.PersonId);
            Assert.Equal(_second, next.VehicleId);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ConcurrentRequestsAllowExactlyOneActiveRental(bool samePerson)
        {
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            async Task<bool> TryRentAsync(Guid vehicle, Guid person)
            {
                await gate.Task;
                try
                {
                    return (await ExecuteAsync(new RentVehicleInput(vehicle, person))).Created != null;
                }
                catch (RentalConflictException)
                {
                    return false;
                }
            }

            var first = TryRentAsync(_first, _person);
            var second = samePerson ? TryRentAsync(_second, _person) : TryRentAsync(_first, Guid.NewGuid());
            gate.SetResult();
            Assert.Single(await Task.WhenAll(first, second), success => success);
            Assert.Single((await ExecuteAsync(new ListAvailableVehiclesInput())).Available.Vehicles);
            await using var scope = _services.CreateAsyncScope();
            var active = await scope.ServiceProvider.GetRequiredService<FleetDbContext>().Rentals.SingleAsync();
            Assert.True(active.IsActive);
            Assert.Equal(samePerson ? _person : _first, samePerson ? active.PersonId : active.VehicleId);
        }

        [Fact]
        public async Task ExpiredVehicleDropsOutOfBothListsAndFailedRentalDoesNotBlockPerson()
        {
            _clock.Now = _clock.Now.AddDays(1);
            var today = DateOnly.FromDateTime(_clock.Now.UtcDateTime);
            await using var scope = _services.CreateAsyncScope();
            var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleRepository>();
            var fleet = await vehicles.ListAsync(Vehicle.OldestEligibleDate(today), today, CancellationToken.None);
            Assert.Equal(_second, Assert.Single(fleet).Id);
            Assert.Equal(_second, Assert.Single((await ExecuteAsync(new ListAvailableVehiclesInput())).Available.Vehicles).Id);
            await Assert.ThrowsAsync<DomainException>(() => ExecuteAsync(new RentVehicleInput(_first, _person)));
            Assert.NotNull((await ExecuteAsync(new RentVehicleInput(_second, _person))).Created);
        }

        private async Task<Output> ExecuteAsync<TInput>(TInput input)
            where TInput : IUseCaseInput
        {
            await using var scope = _services.CreateAsyncScope();
            var useCase = scope.ServiceProvider.GetRequiredService<IUseCase<TInput>>();
            await useCase.Execute(input);
            return scope.ServiceProvider.GetRequiredService<Output>();
        }

        private sealed class TestClock : TimeProvider
        {
            public DateTimeOffset Now { get; set; } = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

            public override DateTimeOffset GetUtcNow() => Now;
        }

        private sealed class Output : IRentalOutputPort, IOutputPortStandard<ListAvailableVehiclesOutput>
        {
            public RentVehicleOutput Created { get; private set; }

            public ListAvailableVehiclesOutput Available { get; private set; }

            public bool Closed { get; private set; }

            public bool Missing { get; private set; }

            public void StandardHandle(RentVehicleOutput response) => Created = response;

            public void StandardHandle(ListAvailableVehiclesOutput response) => Available = response;

            public void Returned() => Closed = true;

            public void NotFoundHandle(string message) => Missing = true;
        }
    }
}
