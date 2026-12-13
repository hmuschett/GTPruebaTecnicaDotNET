using System;
using System.ComponentModel.DataAnnotations;
using GtMotive.Estimate.Microservice.Api.UseCases;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Rentals.Contract
{
    public sealed class RentVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>Gets the identifier of an available vehicle.</summary>
        [Required]
        [NonEmptyGuid]
        public Guid? VehicleId { get; init; }

        /// <summary>Gets the stable identifier of the renter, reused for subsequent rentals.</summary>
        [Required]
        [NonEmptyGuid]
        public Guid? PersonId { get; init; }
    }
}
