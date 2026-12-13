using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.Vehicles.Contract
{
    public sealed class VehicleRequest
    {
        /// <summary>Gets the unique license plate.</summary>
        [Required]
        [StringLength(20)]
        public string LicensePlate { get; init; }

        /// <summary>Gets the manufacturer.</summary>
        [Required]
        [StringLength(80)]
        public string Brand { get; init; }

        /// <summary>Gets the model name.</summary>
        [Required]
        [StringLength(80)]
        public string Model { get; init; }

        /// <summary>Gets the manufacturing date (YYYY-MM-DD) within the last five years, including today in UTC.</summary>
        [Required]
        public DateOnly? ManufactureDate { get; init; }
    }
}
