using System.Linq;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class AvailableVehiclesPresenter : IOutputPortStandard<ListAvailableVehiclesOutput>, IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; }

        public void StandardHandle(ListAvailableVehiclesOutput response) =>
            ActionResult = new OkObjectResult(response.Vehicles.Select(VehicleResponse.From).ToArray());
    }
}
