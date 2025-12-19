using System.Collections.Concurrent;
using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services.Infrastructure;

namespace Payments.Idempotency.Api.Services.Idempotency
{
    public sealed class InMemoryIdempotencyStore : IIdempotencyStore
    {
        private readonly ConcurrentDictionary<string, Entry> _entries = new();
        private readonly TimeSpan _entryTtl;
        private readonly IClock _clock;

        public InMemoryIdempotencyStore(TimeSpan entryTtl, IClock clock)
        {
            if (entryTtl <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(entryTtl), "TTL must be > 0.");

            _entryTtl = entryTtl;
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public bool TryGet(string idempotencyKey, out PaymentResponse response)
        {
            response = default!;

            if (string.IsNullOrWhiteSpace(idempotencyKey))
                return false;

            CleanupExpiredEntries();

            if (!_entries.TryGetValue(idempotencyKey, out var entry))
                return false;

            if (entry.ExpiresAtUtc <= _clock.UtcNow)
            {
                _entries.TryRemove(idempotencyKey, out _);
                return false;
            }

            response = entry.Response;
            return true;
        }

        public void Put(string idempotencyKey, PaymentResponse response)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));

            if (response is null)
                throw new ArgumentNullException(nameof(response));

            CleanupExpiredEntries();

            var expiresAt = _clock.UtcNow.Add(_entryTtl);
            _entries[idempotencyKey] = new Entry(response, expiresAt);
        }

        private void CleanupExpiredEntries()
        {
            var now = _clock.UtcNow;

            foreach (var kvp in _entries)
            {
                if (kvp.Value.ExpiresAtUtc <= now)
                    _entries.TryRemove(kvp.Key, out _);
            }
        }

        private sealed class Entry
        {
            public Entry(PaymentResponse response, DateTime expiresAtUtc)
            {
                Response = response ?? throw new ArgumentNullException(nameof(response));
                ExpiresAtUtc = expiresAtUtc;
            }

            public PaymentResponse Response { get; }
            public DateTime ExpiresAtUtc { get; }
        }
    }
}
