using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class DeleteVehicleHandler(IUseCase<DeleteVehicleInput> useCase, VehiclePresenter presenter)
        : IRequestHandler<DeleteVehicleRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(DeleteVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = new DeleteVehicleInput(request.Id);
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
