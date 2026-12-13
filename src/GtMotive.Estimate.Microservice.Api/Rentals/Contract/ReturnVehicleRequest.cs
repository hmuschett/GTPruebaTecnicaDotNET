using System;
using GtMotive.Estimate.Microservice.Api.UseCases;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Rentals.Contract
{
    internal sealed record ReturnVehicleRequest(Guid RentalId) : IRequest<IWebApiPresenter>;
}
