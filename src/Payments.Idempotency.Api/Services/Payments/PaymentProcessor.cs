using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services.Idempotency;
using Payments.Idempotency.Api.Services.Infrastructure;
using Payments.Idempotency.Api.Services.Validation;

namespace Payments.Idempotency.Api.Services.Payments
{
    public sealed class PaymentProcessor : IPaymentProcessor
    {
        private readonly IIdempotencyStore _idempotencyStore;
        private readonly IPaymentRequestValidator _validator;
        private readonly ITransactionIdGenerator _transactionIdGenerator;
        private readonly IClock _clock;

        public PaymentProcessor(
            IIdempotencyStore idempotencyStore,
            IPaymentRequestValidator validator,
            ITransactionIdGenerator transactionIdGenerator,
            IClock clock)
        {
            _idempotencyStore = idempotencyStore ?? throw new ArgumentNullException(nameof(idempotencyStore));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _transactionIdGenerator = transactionIdGenerator ?? throw new ArgumentNullException(nameof(transactionIdGenerator));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public PaymentResponse ProcessPayment(PaymentRequest request)
        {
            _validator.ValidateAndThrow(request);

            if (_idempotencyStore.TryGet(request.IdempotencyKey, out var priorResponse))
            {
                // Return a "duplicate" response that replays the original transaction id/timestamp
                return new PaymentResponse
                {
                    Status = PaymentStatus.Duplicate,
                    TransactionId = priorResponse.TransactionId,
                    Timestamp = priorResponse.Timestamp
                };
            }

            var now = _clock.UtcNow;

            var successResponse = new PaymentResponse
            {
                Status = PaymentStatus.Success,
                TransactionId = _transactionIdGenerator.NewId(),
                Timestamp = now
            };

            _idempotencyStore.Put(request.IdempotencyKey, successResponse);

            return successResponse;
        }
    }
}
