using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class UpdateVehicleHandler(IUseCase<UpdateVehicleInput> useCase, VehiclePresenter presenter)
        : IRequestHandler<UpdateVehicleRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(UpdateVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = new UpdateVehicleInput(request.Id, request.Body.LicensePlate, request.Body.Brand, request.Body.Model, request.Body.ManufactureDate.Value);
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
