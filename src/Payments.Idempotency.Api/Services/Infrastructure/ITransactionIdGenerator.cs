namespace Payments.Idempotency.Api.Services.Infrastructure
{
    public interface ITransactionIdGenerator
    {
        string NewId();
    }
}
