using System.Collections.Concurrent;
using RedsysBizumDemo.Web.Models;

namespace RedsysBizumDemo.Web.Services;

public class InMemoryPaymentStore : IPaymentStore
{
    private readonly ConcurrentDictionary<string, PaymentNotificationRecord> _records = new(StringComparer.OrdinalIgnoreCase);

    public void Upsert(PaymentNotificationRecord record)
    {
        _records[record.Order] = record;
    }

    public IReadOnlyCollection<PaymentNotificationRecord> GetRecent(int maxItems)
    {
        return _records.Values
            .OrderByDescending(x => x.ReceivedAtUtc)
            .Take(maxItems)
            .ToList();
    }
}
