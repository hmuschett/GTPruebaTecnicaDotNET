using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Rentals.Contract;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Rentals
{
    [ApiController]
    [Route("api/rentals")]
    public sealed class RentalsController(ISender sender) : ControllerBase
    {
        /// <summary>Alquila un vehículo disponible y devuelve el identificador del alquiler.</summary>
        /// <param name="request">Identificadores del vehículo y la persona.</param>
        /// <param name="cancellationToken">Cancelación de la petición.</param>
        /// <returns>Confirmación del alquiler o detalles del error.</returns>
        /// <response code="201">Alquiler registrado. Usa rentalId para devolver el vehículo.</response>
        /// <response code="400">Identificadores inválidos o vehículo fuera del límite de antigüedad.</response>
        /// <response code="404">El vehículo no existe.</response>
        /// <response code="409">La persona o el vehículo ya tienen un alquiler activo.</response>
        [HttpPost]
        [ProducesResponseType(typeof(RentVehicleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Rent([FromBody] RentVehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var presenter = await sender.Send(request, cancellationToken);
            return presenter.ActionResult;
        }

        /// <summary>Devuelve el vehículo del alquiler indicado. Repetir la devolución conserva la fecha original.</summary>
        /// <param name="id">Identificador del alquiler, obtenido al alquilar el vehículo.</param>
        /// <param name="cancellationToken">Cancelación de la petición.</param>
        /// <returns>Confirmación sin contenido o detalles del error.</returns>
        /// <response code="204">El alquiler se ha cerrado o ya estaba cerrado.</response>
        /// <response code="400">El identificador del alquiler es inválido.</response>
        /// <response code="404">El alquiler no existe.</response>
        /// <response code="409">El alquiler cambió durante la operación.</response>
        [HttpPut("{id}/return")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Return([FromRoute, NonEmptyGuid] Guid id, CancellationToken cancellationToken)
        {
            var presenter = await sender.Send(new ReturnVehicleRequest(id), cancellationToken);
            return presenter.ActionResult;
        }
    }
}
