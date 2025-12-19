using Payments.Idempotency.Api.Services.Infrastructure;

namespace Payments.Idempotency.Tests.Fakes;

public sealed class FakeClock : IClock
{
    public FakeClock(DateTime initialUtcNow)
    {
        UtcNow = DateTime.SpecifyKind(initialUtcNow, DateTimeKind.Utc);
    }

    public DateTime UtcNow { get; private set; }

    public void Advance(TimeSpan by)
    {
        UtcNow = UtcNow.Add(by);
    }
}
