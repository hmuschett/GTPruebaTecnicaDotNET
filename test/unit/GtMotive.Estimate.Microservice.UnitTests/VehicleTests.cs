using System;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests
{
    public sealed class VehicleTests
    {
        [Theory]
        [InlineData(-1)]
        [InlineData(1)]
        public void CreateRejectsDatesOutsideFleetWindow(int side)
        {
            var today = new DateOnly(2026, 12, 11);
            var invalid = side < 0 ? today.AddYears(-5).AddDays(-1) : today.AddDays(1);
            Assert.Throws<DomainException>(() => Vehicle.Create("AB123", "Toyota", "Corolla", invalid, today));
        }

        [Theory]
        [InlineData(null, "Seat", "Leon")]
        [InlineData("  ", "Seat", "Leon")]
        [InlineData("AB123", " ", "Leon")]
        [InlineData("AB123", "Seat", null)]
        [InlineData("123456789012345678901", "Seat", "Leon")]
        public void CreateRejectsInvalidVehicleDetails(string plate, string brand, string model)
        {
            var today = new DateOnly(2026, 12, 11);
            Assert.Throws<DomainException>(() => Vehicle.Create(plate, brand, model, today, today));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(1)]
        public void RejectedUpdatePreservesAllVehicleDetails(int side)
        {
            var today = new DateOnly(2026, 12, 11);
            var vehicle = Vehicle.Create("AB123", " Toyota ", " Corolla ", today, today);
            var invalid = side < 0 ? today.AddYears(-5).AddDays(-1) : today.AddDays(1);

            Assert.Throws<DomainException>(() => vehicle.ChangeDetails("BB999", "Seat", "Leon", invalid, today));
            Assert.Equal("AB123", vehicle.LicensePlate);
            Assert.Equal("Toyota", vehicle.Brand);
            Assert.Equal("Corolla", vehicle.Model);
            Assert.Equal(today, vehicle.ManufactureDate);
        }

        [Fact]
        public void LeapDayVehicleRemainsEligibleThroughFebruaryOfFifthYear()
        {
            var manufactured = new DateOnly(2020, 2, 29);
            var vehicle = Vehicle.Create("ABC", "Seat", "Leon", manufactured, new DateOnly(2025, 2, 28));
            Assert.Throws<DomainException>(() => vehicle.EnsureEligibleOn(new DateOnly(2025, 3, 1)));
        }

        [Fact]
        public void CreateAcceptsFiveYearBoundaryAndNormalizesPlate()
        {
            var today = new DateOnly(2026, 12, 11);
            var vehicle = Vehicle.Create(" ab123 ", "Toyota", "Corolla", today.AddYears(-5), today);
            Assert.Equal("AB123", vehicle.LicensePlate);
        }
    }
}
