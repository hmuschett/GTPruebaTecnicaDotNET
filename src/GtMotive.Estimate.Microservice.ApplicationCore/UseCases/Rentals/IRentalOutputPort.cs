namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals
{
    /// <summary>Reports rental creation, successful returns and missing resources.</summary>
    public interface IRentalOutputPort : IOutputPortStandard<RentVehicleOutput>, IOutputPortNotFound
    {
        /// <summary>Confirms the rental is closed, including a repeated return.</summary>
        void Returned();
    }
}
