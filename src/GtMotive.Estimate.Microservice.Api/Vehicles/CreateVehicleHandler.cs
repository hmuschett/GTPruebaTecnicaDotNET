using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class CreateVehicleHandler(IUseCase<CreateVehicleInput> useCase, VehiclePresenter presenter)
        : IRequestHandler<CreateVehicleRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = new CreateVehicleInput(request.Body.LicensePlate, request.Body.Brand, request.Body.Model, request.Body.ManufactureDate.Value);
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
