namespace Payments.Idempotency.Api.Services.Infrastructure
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }
}
