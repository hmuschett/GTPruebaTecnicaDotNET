using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    [ApiController]
    [Route("api/vehicles")]
    public sealed class VehiclesController(ISender sender) : ControllerBase
    {
        /// <summary>Lista la flota vigente, incluidos los vehículos alquilados.</summary>
        /// <param name="cancellationToken">Cancelación de la petición.</param>
        /// <returns>Vehículos vigentes.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<VehicleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var presenter = await sender.Send(new ListVehiclesRequest(), cancellationToken);
            return presenter.ActionResult;
        }

        /// <summary>Lista por matrícula los vehículos de hasta cinco años sin un alquiler activo.</summary>
        /// <param name="cancellationToken">Cancelación de la petición.</param>
        /// <returns>Vehículos que se pueden alquilar.</returns>
        /// <response code="200">Vehículos disponibles o una lista vacía.</response>
        [HttpGet("available")]
        [ProducesResponseType(typeof(IReadOnlyList<VehicleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Available(CancellationToken cancellationToken)
        {
            var presenter = await sender.Send(new ListAvailableVehiclesRequest(), cancellationToken);
            return presenter.ActionResult;
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        {
            var presenter = await sender.Send(new GetVehicleByIdRequest(id), cancellationToken);
            return presenter.ActionResult;
        }

        /// <summary>Registra un vehículo en la flota.</summary>
        /// <param name="request">Matrícula, marca, modelo y fecha de fabricación.</param>
        /// <param name="cancellationToken">Cancelación de la petición.</param>
        /// <returns>Vehículo registrado.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] VehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var presenter = await sender.Send(new CreateVehicleRequest(request), cancellationToken);
            return presenter.ActionResult;
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] VehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var presenter = await sender.Send(new UpdateVehicleRequest(id, request), cancellationToken);
            return presenter.ActionResult;
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var presenter = await sender.Send(new DeleteVehicleRequest(id), cancellationToken);
            return presenter.ActionResult;
        }
    }
}
