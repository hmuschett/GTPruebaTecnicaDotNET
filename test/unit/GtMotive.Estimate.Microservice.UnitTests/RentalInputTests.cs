using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests
{
    public sealed class RentalInputTests
    {
        private readonly Mock<IUnitOfWork> _work = new(MockBehavior.Strict);
        private readonly Mock<IRentalRepository> _rentals = new(MockBehavior.Strict);
        private readonly Mock<IRentalOutputPort> _output = new(MockBehavior.Strict);

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task RentRejectsEmptyIdentifierBeforeTransaction(bool emptyVehicle)
        {
            var vehicles = new Mock<IVehicleRepository>(MockBehavior.Strict);
            var useCase = new RentVehicleUseCase(vehicles.Object, _rentals.Object, _work.Object, TimeProvider.System, _output.Object);
            var input = emptyVehicle
                ? new RentVehicleInput(Guid.Empty, Guid.NewGuid())
                : new RentVehicleInput(Guid.NewGuid(), Guid.Empty);

            await Assert.ThrowsAsync<DomainException>(() => useCase.Execute(input));
            _work.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ReturnRejectsEmptyIdentifierBeforeTransaction()
        {
            var useCase = new ReturnVehicleUseCase(_rentals.Object, _work.Object, TimeProvider.System, _output.Object);

            await Assert.ThrowsAsync<DomainException>(() => useCase.Execute(new ReturnVehicleInput(Guid.Empty)));
            _work.VerifyNoOtherCalls();
        }
    }
}
