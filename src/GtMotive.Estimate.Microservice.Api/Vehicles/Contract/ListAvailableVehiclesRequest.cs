using GtMotive.Estimate.Microservice.Api.UseCases;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles.Contract
{
    internal sealed record ListAvailableVehiclesRequest : IRequest<IWebApiPresenter>;
}
