using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services.Idempotency;
using Payments.Idempotency.Tests.Fakes;
using Xunit;

namespace Payments.Idempotency.Tests.Services.Idempotency;

public sealed class InMemoryIdempotencyStoreTests
{
    [Fact]
    public void Put_Then_TryGet_Returns_Stored_Response()
    {
        var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

        var key = "abc-123";
        var response = new PaymentResponse
        {
            Status = "Success",
            TransactionId = "tx123",
            Timestamp = clock.UtcNow
        };

        store.Put(key, response);

        var found = store.TryGet(key, out var stored);

        Assert.True(found);
        Assert.NotNull(stored);
        Assert.Equal("Success", stored.Status);
        Assert.Equal("tx123", stored.TransactionId);
        Assert.Equal(clock.UtcNow, stored.Timestamp);
    }

    [Fact]
    public void TryGet_Blank_Key_Returns_False()
    {
        var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

        var found = store.TryGet("   ", out var _);

        Assert.False(found);
    }

    [Fact]
    public void Put_Blank_Key_Throws()
    {
        var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryIdempotencyStore(TimeSpan.FromSeconds(5), clock);

        var response = new PaymentResponse
        {
            Status = "Success",
            TransactionId = "tx123",
            Timestamp = clock.UtcNow
        };

        Assert.Throws<ArgumentException>(() => store.Put(" ", response));
    }

    [Fact]
    public void Entry_Expires_After_Ttl()
    {
        var clock = new FakeClock(new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc));
        var ttl = TimeSpan.FromSeconds(5);
        var store = new InMemoryIdempotencyStore(ttl, clock);

        var key = "abc-123";
        store.Put(key, new PaymentResponse
        {
            Status = "Success",
            TransactionId = "tx123",
            Timestamp = clock.UtcNow
        });

        clock.Advance(ttl + TimeSpan.FromMilliseconds(1));

        var found = store.TryGet(key, out var _);

        Assert.False(found);
    }
}
