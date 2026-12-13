using System;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests
{
    public sealed class RentalTests
    {
        private static readonly DateTimeOffset Start = new(2026, 12, 12, 10, 0, 0, TimeSpan.FromHours(1));
        private static readonly DateOnly Today = DateOnly.FromDateTime(Start.UtcDateTime);

        [Fact]
        public void OpenAcceptsFiveYearBoundaryAndRecordsUtc()
        {
            var vehicle = CreateVehicle();
            var personId = Guid.NewGuid();
            var rental = Rental.Open(vehicle, personId, Start);

            Assert.NotEqual(Guid.Empty, rental.Id);
            Assert.Equal(vehicle.Id, rental.VehicleId);
            Assert.Equal(personId, rental.PersonId);
            Assert.Equal(Start, rental.RentedAtUtc);
            Assert.Equal(TimeSpan.Zero, rental.RentedAtUtc.Offset);
            Assert.True(rental.IsActive);
            Assert.Null(rental.ReturnedAtUtc);
        }

        [Fact]
        public void OpenRequiresAPerson()
        {
            Assert.Throws<DomainException>(() => Rental.Open(CreateVehicle(), Guid.Empty, Start));
        }

        [Fact]
        public void OpenRechecksEligibilityOnTheUtcDate()
        {
            var vehicle = CreateVehicle();
            var tomorrow = Start.AddDays(1);
            Assert.Throws<DomainException>(() => Rental.Open(vehicle, Guid.NewGuid(), tomorrow));

            // Local midnight is still the previous day in UTC.
            var beforeMidnightUtc = tomorrow.AddHours(-10);
            Assert.True(Rental.Open(vehicle, Guid.NewGuid(), beforeMidnightUtc).IsActive);
        }

        [Fact]
        public void EarlyReturnDoesNotChangeTheRental()
        {
            var rental = Rental.Open(CreateVehicle(), Guid.NewGuid(), Start);
            Assert.Throws<DomainException>(() => rental.Return(Start.AddTicks(-1)));
            Assert.True(rental.IsActive);
        }

        [Fact]
        public void ReturnAfterVehicleAgesOutKeepsFirstReturnTimeOnRetry()
        {
            var rental = Rental.Open(CreateVehicle(), Guid.NewGuid(), Start);
            rental.Return(Start.AddDays(1));
            rental.Return(Start.AddDays(2));

            Assert.False(rental.IsActive);
            Assert.Equal(Start.AddDays(1), rental.ReturnedAtUtc);
            Assert.Equal(TimeSpan.Zero, rental.ReturnedAtUtc.Value.Offset);
        }

        private static Vehicle CreateVehicle() => Vehicle.Create("AB123", "Toyota", "Corolla", Today.AddYears(-5), Today);
    }
}
