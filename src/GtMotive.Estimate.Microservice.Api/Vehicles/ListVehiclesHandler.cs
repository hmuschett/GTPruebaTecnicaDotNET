using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class ListVehiclesHandler(IUseCase<ListVehiclesInput> useCase, VehiclePresenter presenter)
        : IRequestHandler<ListVehiclesRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(ListVehiclesRequest request, CancellationToken cancellationToken)
        {
            var input = new ListVehiclesInput();
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
