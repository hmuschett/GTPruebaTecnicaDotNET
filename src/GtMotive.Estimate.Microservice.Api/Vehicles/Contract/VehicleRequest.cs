using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.Vehicles.Contract
{
    public sealed class VehicleRequest
    {
        [Required]
        [StringLength(20)]
        public string LicensePlate { get; init; }

        [Required]
        [StringLength(80)]
        public string Brand { get; init; }

        [Required]
        [StringLength(80)]
        public string Model { get; init; }

        [Required]
        public DateOnly? ManufactureDate { get; init; }
    }
}
