using System.ComponentModel.DataAnnotations;

namespace Payments.Idempotency.Api.Models
{
    public class PaymentRequest
    {
        [RegularExpression("^[a-zA-Z0-9-_]{1,100}$", ErrorMessage = "Invalid IdempotencyKey format.")]
        public required string IdempotencyKey { get; set; } // Uniquely identifies the request

        [RegularExpression("^[a-zA-Z0-9]{1,50}$", ErrorMessage = "Invalid AccountId format.")]
        public required string AccountId { get; set; }     // Account to debit

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }      // Payment amount

        [RegularExpression("^(CreditCard|BankTransfer)$", ErrorMessage = "Invalid PaymentMethod.")]
        public required string PaymentMethod { get; set; } // e.g., "CreditCard", "BankTransfer"
    }
}
