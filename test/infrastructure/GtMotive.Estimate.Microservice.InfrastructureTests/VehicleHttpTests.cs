using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests
{
    public sealed class VehicleHttpTests
    {
        [Theory]
        [InlineData("  ", "Toyota", "Corolla", "2026-01-01", "licensePlate")]
        [InlineData("123456789012345678901", "Toyota", "Corolla", "2026-01-01", "licensePlate")]
        [InlineData("AB123", null, "Corolla", "2026-01-01", "brand")]
        [InlineData("AB123", "Toyota", " ", "2026-01-01", "model")]
        [InlineData("AB123", "Toyota", "Corolla", "2026-02-30", "manufactureDate")]
        public async Task InvalidVehicleIsRejectedBeforeDispatch(string licensePlate, string brand, string model, string manufactureDate, string field)
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            var body = new { licensePlate, brand, model, manufactureDate };
            using var response = await client.PostAsJsonAsync("/api/vehicles", body);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Contains(problem.Errors.Keys, key => key.EndsWith(field, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task MissingManufactureDateReturnsBadRequest()
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            using var response = await client.PostAsJsonAsync("/api/vehicles", new { licensePlate = "1234ABC", brand = "Toyota", model = "Corolla" });
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
