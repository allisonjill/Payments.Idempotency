using Payments.Idempotency.Api.Models;

namespace Payments.Idempotency.Api.Services.Validation
{
    public interface IPaymentRequestValidator
    {
        void ValidateAndThrow(PaymentRequest request);
    }
}
