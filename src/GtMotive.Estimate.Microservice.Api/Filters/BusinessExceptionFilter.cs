using System;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GtMotive.Estimate.Microservice.Api.Filters
{
    public sealed class BusinessExceptionFilter(IAppLogger<BusinessExceptionFilter> appLogger) : IExceptionFilter
    {
        private readonly IAppLogger<BusinessExceptionFilter> _appLogger = appLogger;

        public void OnException(ExceptionContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.Exception is OperationCanceledException && context.HttpContext.RequestAborted.IsCancellationRequested)
            {
                return;
            }

            var conflictTitle = context.Exception switch
            {
                VehicleConflictException => "Vehicle conflict",
                RentalConflictException => "Rental conflict",
                _ => null,
            };

            if (conflictTitle is not null)
            {
                context.Result = new ConflictObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = conflictTitle,
                    Detail = context.Exception.Message,
                    Instance = context.HttpContext.Request.Path,
                });
                context.ExceptionHandled = true;
                return;
            }

            if (context.Exception is DomainException)
            {
                var problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = context.Exception.Message,
                    Instance = context.HttpContext.Request.Path,
                };

                _appLogger.LogWarning("Domain Exception: {status} - {detail}", problemDetails.Status, problemDetails.Detail);

                context.Result = new BadRequestObjectResult(problemDetails);
                context.ExceptionHandled = true;
            }
            else
            {
                var problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred while processing the request.",
                    Instance = context.HttpContext.Request.Path,
                };

                _appLogger.LogError(context.Exception, "Unhandled Exception");

                context.Result = new InternalServerErrorObjectResult(problemDetails);
                context.ExceptionHandled = true;
            }
        }
    }
}
