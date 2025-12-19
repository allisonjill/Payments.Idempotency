namespace Payments.Idempotency.Api.Services.Infrastructure
{
    public sealed class GuidTransactionIdGenerator : ITransactionIdGenerator
    {
        public string NewId() => Guid.NewGuid().ToString("N");
    }
}
