using System.Collections.Generic;
using System.Threading.Tasks;

namespace PayOsDemo.Contract
{
    public interface IPayOsService
    {
        Task<string> CreatePaymentLinkAsync(int amountVnd, string orderCode, string description );

        bool VerifyWebhookSignature( Dictionary<string, object?> data, string signature );
    }
}
