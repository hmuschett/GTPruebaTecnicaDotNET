using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests
{
    public sealed class RentalHttpTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        [InlineData("invalid")]
        public async Task InvalidPersonIsRejectedBeforeOpeningRental(string personId)
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            using var response = await client.PostAsJsonAsync("/api/rentals", new { vehicleId = Guid.NewGuid(), personId });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Contains(problem.Errors.Keys, key => key.EndsWith("personId", StringComparison.OrdinalIgnoreCase));
        }

        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        [InlineData("invalid")]
        public async Task InvalidVehicleIsRejectedBeforeOpeningRental(string vehicleId)
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            using var response = await client.PostAsJsonAsync("/api/rentals", new { vehicleId, personId = Guid.NewGuid() });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Contains(problem.Errors.Keys, key => key.EndsWith("vehicleId", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task MissingVehicleIdIsRejectedBeforeOpeningRental()
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            using var response = await client.PostAsJsonAsync("/api/rentals", new { personId = Guid.NewGuid() });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Contains(problem.Errors.Keys, key => key.Equals("vehicleId", StringComparison.OrdinalIgnoreCase));
        }

        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        [InlineData("invalid")]
        public async Task InvalidRentalIdIsRejectedBeforeReturningVehicle(string rentalId)
        {
            using var fixture = new GenericInfrastructureTestServerFixture();
            using var client = fixture.Server.CreateClient();
            var uri = new Uri($"/api/rentals/{rentalId}/return", UriKind.Relative);
            using var response = await client.PutAsync(uri, null);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
