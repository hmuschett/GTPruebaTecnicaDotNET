using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>A vehicle registered in the rental fleet.</summary>
    public sealed class Vehicle
    {
        private Vehicle()
        {
        }

        /// <summary>Gets the permanent fleet identifier.</summary>
        public Guid Id { get; private set; }

        /// <summary>Gets the normalized registration plate.</summary>
        public string LicensePlate { get; private set; }

        /// <summary>Gets the vehicle manufacturer.</summary>
        public string Brand { get; private set; }

        /// <summary>Gets the model name.</summary>
        public string Model { get; private set; }

        /// <summary>Gets the manufacturing date.</summary>
        public DateOnly ManufactureDate { get; private set; }

        /// <summary>Registers a vehicle eligible for the fleet on the supplied date.</summary>
        /// <param name="licensePlate">Vehicle registration plate.</param>
        /// <param name="brand">Vehicle manufacturer.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Date on which the vehicle was manufactured.</param>
        /// <param name="today">Current calendar date used for the fleet age rule.</param>
        /// <returns>The validated vehicle with a new identifier.</returns>
        public static Vehicle Create(string licensePlate, string brand, string model, DateOnly manufactureDate, DateOnly today)
        {
            var vehicle = new Vehicle { Id = Guid.NewGuid() };
            vehicle.ChangeDetails(licensePlate, brand, model, manufactureDate, today);
            return vehicle;
        }

        /// <summary>Computes the oldest eligible manufacturing date, inclusive.</summary>
        /// <param name="today">Current calendar date used for the fleet age rule.</param>
        /// <returns>The earliest manufacturing date permitted today.</returns>
        public static DateOnly OldestEligibleDate(DateOnly today) => today.AddYears(-5);

        /// <summary>Validates and replaces the editable details of the vehicle.</summary>
        /// <param name="licensePlate">Vehicle registration plate.</param>
        /// <param name="brand">Vehicle manufacturer.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Date on which the vehicle was manufactured.</param>
        /// <param name="today">Current calendar date used for the fleet age rule.</param>
        public void ChangeDetails(string licensePlate, string brand, string model, DateOnly manufactureDate, DateOnly today)
        {
            EnsureEligible(manufactureDate, today);

            var plate = RequiredText(licensePlate, 20, nameof(licensePlate)).ToUpperInvariant();
            var cleanBrand = RequiredText(brand, 80, nameof(brand));
            var cleanModel = RequiredText(model, 80, nameof(model));

            LicensePlate = plate;
            Brand = cleanBrand;
            Model = cleanModel;
            ManufactureDate = manufactureDate;
        }

        /// <summary>Checks that the vehicle belongs to the fleet on a given date.</summary>
        /// <param name="today">Date on which to apply the age policy.</param>
        public void EnsureEligibleOn(DateOnly today) => EnsureEligible(ManufactureDate, today);

        private static void EnsureEligible(DateOnly manufactureDate, DateOnly today)
        {
            if (manufactureDate < OldestEligibleDate(today) || manufactureDate > today)
            {
                throw new DomainException("Manufacture date must be within the last five years, including today.");
            }
        }

        private static string RequiredText(string value, int maximumLength, string field)
        {
            var text = value?.Trim();
            if (string.IsNullOrEmpty(text) || text.Length > maximumLength)
            {
                throw new DomainException($"{field} must contain between 1 and {maximumLength} characters.");
            }

            return text;
        }
    }
}
