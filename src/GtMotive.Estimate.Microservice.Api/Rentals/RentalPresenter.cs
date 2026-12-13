using GtMotive.Estimate.Microservice.Api.Rentals.Contract;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Rentals
{
    internal sealed class RentalPresenter : IRentalOutputPort, IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; }

        public void StandardHandle(RentVehicleOutput response)
        {
            var body = new RentVehicleResponse(response.RentalId, response.VehicleId, response.PersonId, response.RentedAtUtc);
            ActionResult = new ObjectResult(body) { StatusCode = StatusCodes.Status201Created };
        }

        public void Returned() => ActionResult = new NoContentResult();

        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = message,
            });
        }
    }
}
