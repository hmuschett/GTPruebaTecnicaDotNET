using GtMotive.Estimate.Microservice.Api.Rentals;
using GtMotive.Estimate.Microservice.Api.Vehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            services.AddScoped<RentalPresenter>();
            services.AddScoped<IRentalOutputPort>(provider => provider.GetRequiredService<RentalPresenter>());
            services.AddScoped<VehiclePresenter>();
            services.AddScoped<IVehicleOutputPort>(provider => provider.GetRequiredService<VehiclePresenter>());
            services.AddScoped<AvailableVehiclesPresenter>();
            services.AddScoped<IOutputPortStandard<ListAvailableVehiclesOutput>>(provider => provider.GetRequiredService<AvailableVehiclesPresenter>());
            return services;
        }
    }
}
