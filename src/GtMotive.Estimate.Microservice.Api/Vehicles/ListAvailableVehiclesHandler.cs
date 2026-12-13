using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class ListAvailableVehiclesHandler(IUseCase<ListAvailableVehiclesInput> useCase, AvailableVehiclesPresenter presenter)
        : IRequestHandler<ListAvailableVehiclesRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(ListAvailableVehiclesRequest request, CancellationToken cancellationToken)
        {
            await useCase.Execute(new ListAvailableVehiclesInput(), cancellationToken);
            return presenter;
        }
    }
}
