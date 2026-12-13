using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Rentals.Contract;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Rentals
{
    internal sealed class RentVehicleHandler(IUseCase<RentVehicleInput> useCase, RentalPresenter presenter)
        : IRequestHandler<RentVehicleRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(RentVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = new RentVehicleInput(request.VehicleId.GetValueOrDefault(), request.PersonId.GetValueOrDefault());
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
