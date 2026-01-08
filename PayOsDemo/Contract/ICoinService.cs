using PayOsDemo.DTOs;

namespace PayOsDemo.Contract
{
    public interface ICoinService
    {
        Task<string> CreateTopupAsync(CreateTopupRequestDto req);

        Task ConfirmPaidAsync(string orderCode);
    }
}
