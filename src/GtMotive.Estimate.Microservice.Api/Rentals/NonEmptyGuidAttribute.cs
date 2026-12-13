using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.Rentals
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    internal sealed class NonEmptyGuidAttribute : ValidationAttribute
    {
        public NonEmptyGuidAttribute()
            : base("The {0} field must be a non-empty GUID.")
        {
        }

        public override bool IsValid(object value) => value is null || (value is Guid id && id != Guid.Empty);
    }
}
