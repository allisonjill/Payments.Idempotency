
namespace Payments.Idempotency.Api.Models
{
    public class PaymentResponse
    {
        public required string Status { get; set; } // e.g., "Success" or "Duplicate"
        public required string TransactionId { get; set; }
        public required DateTime Timestamp {get; set; }
    }
}