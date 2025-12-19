using Payments.Idempotency.Api.Services.Infrastructure;

namespace Payments.Idempotency.Tests.Fakes;

public sealed class FakeTransactionIdGenerator : ITransactionIdGenerator
{
    private readonly string _id;

    public FakeTransactionIdGenerator(string id)
    {
        _id = id;
    }

    public string NewId() => _id;
}
