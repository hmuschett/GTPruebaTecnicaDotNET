using System.Collections.Generic;
using System.Linq;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    internal sealed class VehiclePresenter : IVehicleOutputPort, IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; }

        public void Created(Vehicle vehicle) =>
            ActionResult = new CreatedAtActionResult(nameof(VehiclesController.Get), null, new { id = vehicle.Id }, VehicleResponse.From(vehicle));

        public void Found(Vehicle vehicle) => ActionResult = new OkObjectResult(VehicleResponse.From(vehicle));

        public void Listed(IReadOnlyList<Vehicle> vehicles) =>
            ActionResult = new OkObjectResult(vehicles.Select(VehicleResponse.From).ToArray());

        public void Completed() => ActionResult = new NoContentResult();

        public void NotFoundHandle(string message) =>
            ActionResult = new NotFoundObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = message,
            });
    }
}
