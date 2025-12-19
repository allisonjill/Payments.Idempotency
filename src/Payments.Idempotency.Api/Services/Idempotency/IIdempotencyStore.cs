using Payments.Idempotency.Api.Models;

namespace Payments.Idempotency.Api.Services.Idempotency
{
    public interface IIdempotencyStore
    {
        bool TryGet(string idempotencyKey, out PaymentResponse response);
        void Put(string idempotencyKey, PaymentResponse response);
    }
}
