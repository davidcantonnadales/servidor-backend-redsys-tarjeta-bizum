using RedsysBizumDemo.Web.Models;

namespace RedsysBizumDemo.Web.Services;

public interface IPaymentStore
{
    void Upsert(PaymentNotificationRecord record);
    IReadOnlyCollection<PaymentNotificationRecord> GetRecent(int maxItems);
}
