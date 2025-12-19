using System.ComponentModel.DataAnnotations;
using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services.Idempotency;
using Payments.Idempotency.Api.Services.Payments;
using Payments.Idempotency.Api.Services.Validation;
using Payments.Idempotency.Tests.Fakes;
using Xunit;

namespace Payments.Idempotency.Tests.Services.Payments
{
    public sealed class PaymentProcessorTests
    {
        [Fact]
        public void ProcessPayment_NewKey_ReturnsSuccess_AndStoresResponse()
        {
            // Arrange
            var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
            var idGenerator = new FakeTransactionIdGenerator("tx-1");
            var validator = new DataAnnotationsPaymentRequestValidator();
            var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

            var processor = new PaymentProcessor(store, validator, idGenerator, clock);

            var request = new PaymentRequest
            {
                IdempotencyKey = "abc-123",
                AccountId = "acct1",
                Amount = 10.50m,
                PaymentMethod = "CreditCard"
            };

            // Act
            var response = processor.ProcessPayment(request);

            // Assert
            Assert.Equal(PaymentStatus.Success, response.Status);
            Assert.Equal("tx-1", response.TransactionId);
            Assert.Equal(clock.UtcNow, response.Timestamp);

            // Confirm it was stored (idempotency replay)
            var found = store.TryGet("abc-123", out var stored);
            Assert.True(found);
            Assert.Equal("tx-1", stored.TransactionId);
            Assert.Equal(PaymentStatus.Success, stored.Status); // stored response remains Success
        }

        [Fact]
        public void ProcessPayment_DuplicateKey_ReturnsDuplicate_WithOriginalTransactionIdAndTimestamp()
        {
            // Arrange
            var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
            var idGenerator = new FakeTransactionIdGenerator("tx-original");
            var validator = new DataAnnotationsPaymentRequestValidator();
            var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

            var processor = new PaymentProcessor(store, validator, idGenerator, clock);

            var request = new PaymentRequest
            {
                IdempotencyKey = "dup-key",
                AccountId = "acct1",
                Amount = 5.00m,
                PaymentMethod = "BankTransfer"
            };

            // Act 1: first call (success)
            var first = processor.ProcessPayment(request);

            // Move clock forward but still within TTL
            clock.Advance(TimeSpan.FromSeconds(2));

            // Act 2: duplicate call
            var second = processor.ProcessPayment(request);

            // Assert
            Assert.Equal(PaymentStatus.Success, first.Status);
            Assert.Equal(PaymentStatus.Duplicate, second.Status);

            // Duplicate should replay original transaction info
            Assert.Equal(first.TransactionId, second.TransactionId);
            Assert.Equal(first.Timestamp, second.Timestamp);

            // Also ensure the stored entry is still the original Success response
            var found = store.TryGet("dup-key", out var stored);
            Assert.True(found);
            Assert.Equal(PaymentStatus.Success, stored.Status);
            Assert.Equal(first.TransactionId, stored.TransactionId);
            Assert.Equal(first.Timestamp, stored.Timestamp);
        }

        [Fact]
        public void ProcessPayment_InvalidRequest_ThrowsValidationException()
        {
            // Arrange
            var clock = new FakeClock(DateTime.UtcNow);
            var idGenerator = new FakeTransactionIdGenerator("tx-ignored");
            var validator = new DataAnnotationsPaymentRequestValidator();
            var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

            var processor = new PaymentProcessor(store, validator, idGenerator, clock);

            var badRequest = new PaymentRequest
            {
                IdempotencyKey = "!!!", // invalid per regex
                AccountId = "acct1",
                Amount = 10m,
                PaymentMethod = "CreditCard"
            };

            // Act + Assert
            Assert.Throws<ValidationException>(() => processor.ProcessPayment(badRequest));
        }
    }
}
