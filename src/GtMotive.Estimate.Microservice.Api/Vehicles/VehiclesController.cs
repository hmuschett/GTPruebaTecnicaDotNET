using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.Vehicles;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Vehicles
{
    [ApiController]
    [Route("api/vehicles")]
    public sealed class VehiclesController(VehicleCatalog catalog) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Vehicle>>> List(CancellationToken cancellationToken)
        {
            return Ok(await catalog.ListAsync(cancellationToken));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Vehicle>> Get(Guid id, CancellationToken cancellationToken)
        {
            var vehicle = await catalog.FindAsync(id, cancellationToken);
            return vehicle is null ? NotFound() : Ok(vehicle);
        }

        [HttpPost]
        public async Task<ActionResult<Vehicle>> Create([FromBody] VehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            var vehicle = await catalog.CreateAsync(request.LicensePlate, request.Brand, request.Model, request.ManufactureDate.Value);
            return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, vehicle);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] VehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var updated = await catalog.UpdateAsync(id, request.LicensePlate, request.Brand, request.Model, request.ManufactureDate.Value, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var removed = await catalog.DeleteAsync(id, cancellationToken);
            return removed ? NoContent() : NotFound();
        }
    }
}
