using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Rentals.Contract;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.Rentals
{
    internal sealed class ReturnVehicleHandler(IUseCase<ReturnVehicleInput> useCase, RentalPresenter presenter)
        : IRequestHandler<ReturnVehicleRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(ReturnVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = new ReturnVehicleInput(request.RentalId);
            await useCase.Execute(input, cancellationToken);
            return presenter;
        }
    }
}
