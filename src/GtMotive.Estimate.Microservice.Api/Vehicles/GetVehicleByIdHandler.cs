using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class GetVehicleByIdHandler(IUseCase<GetVehicleByIdInput> useCase, VehiclePresenter presenter)
        : IRequestHandler<GetVehicleByIdRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(GetVehicleByIdRequest request, CancellationToken cancellationToken)
        {
            var input = new GetVehicleByIdInput(request.Id);
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
