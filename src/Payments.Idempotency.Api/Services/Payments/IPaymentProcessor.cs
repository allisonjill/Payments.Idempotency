using Payments.Idempotency.Api.Models;

namespace Payments.Idempotency.Api.Services.Payments
{
    public interface IPaymentProcessor
    {
        PaymentResponse ProcessPayment(PaymentRequest request);
    }
}
