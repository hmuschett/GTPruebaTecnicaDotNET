using System;
using GtMotive.Estimate.Microservice.Api.UseCases;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles.Contract
{
    public sealed record UpdateVehicleRequest(Guid Id, VehicleRequest Body) : IRequest<IWebApiPresenter>;
}
