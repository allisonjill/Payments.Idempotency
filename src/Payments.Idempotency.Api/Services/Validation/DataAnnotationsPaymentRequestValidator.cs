using System.ComponentModel.DataAnnotations;
using Payments.Idempotency.Api.Models;

namespace Payments.Idempotency.Api.Services.Validation
{
    public sealed class DataAnnotationsPaymentRequestValidator : IPaymentRequestValidator
    {
        public void ValidateAndThrow(PaymentRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var context = new ValidationContext(request);
            Validator.ValidateObject(request, context, validateAllProperties: true);
        }
    }
}
