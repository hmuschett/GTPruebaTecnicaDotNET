using System;
using System.IO;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.Vehicles.Contract;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests
{
    public sealed class VehiclePersistenceTests
    {
        [Fact]
        public async Task CrudPersistsBetweenScopesAndRejectsDuplicatePlates()
        {
            var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
            try
            {
                var services = new ServiceCollection();
                services.AddApiDependencies();
                services.AddLogging();
                services.AddPersistence(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
                await using var provider = services.BuildServiceProvider();
                await using (var scope = provider.CreateAsyncScope())
                {
                    await scope.ServiceProvider.GetRequiredService<FleetDbContext>().Database.MigrateAsync();
                }

                async Task<IActionResult> SendAsync(IRequest<IWebApiPresenter> request)
                {
                    await using var scope = provider.CreateAsyncScope();
                    var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                    return (await sender.Send(request)).ActionResult;
                }

                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var create = new CreateVehicleRequest(new VehicleRequest
                {
                    LicensePlate = " ab123 ",
                    Brand = "Toyota",
                    Model = "Corolla",
                    ManufactureDate = today,
                });
                var created = Assert.IsType<CreatedAtActionResult>(await SendAsync(create));
                var id = Assert.IsType<VehicleResponse>(created.Value).Id;
                var list = Assert.IsType<OkObjectResult>(await SendAsync(new ListVehiclesRequest()));
                Assert.Equal("AB123", Assert.Single(Assert.IsType<VehicleResponse[]>(list.Value)).LicensePlate);
                await Assert.ThrowsAsync<VehicleConflictException>(() => SendAsync(create));

                var update = new UpdateVehicleRequest(id, new VehicleRequest
                {
                    LicensePlate = "AB456",
                    Brand = "Seat",
                    Model = "Leon",
                    ManufactureDate = today,
                });
                Assert.IsType<NoContentResult>(await SendAsync(update));
                var get = new GetVehicleByIdRequest(id);
                var found = Assert.IsType<OkObjectResult>(await SendAsync(get));
                Assert.Equal("AB456", Assert.IsType<VehicleResponse>(found.Value).LicensePlate);

                var delete = new DeleteVehicleRequest(id);
                Assert.IsType<NoContentResult>(await SendAsync(delete));
                Assert.IsType<NotFoundObjectResult>(await SendAsync(get));
                Assert.IsType<NotFoundObjectResult>(await SendAsync(update));
                Assert.IsType<NotFoundObjectResult>(await SendAsync(delete));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
