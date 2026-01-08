using Microsoft.AspNetCore.Mvc;
using PayOsDemo.Contract;
using PayOsDemo.DTOs;

namespace PayOsDemo.Controllers;

[ApiController]
[Route("api/topup")]
public class TopupController : ControllerBase
{
    private readonly ICoinService _coinService;

    public TopupController(ICoinService coinService)
    {
        _coinService = coinService;
    }

    // POST /api/topup
    // body: { "walletId": 1, "coinPackageId": 2 }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTopupRequestDto req)
    {
        var checkoutUrl = await _coinService.CreateTopupAsync(req);

        return Ok(new
        {
            walletId = req.WalletId,
            coinPackageId = req.CoinPackageId,
            checkoutUrl
        });
    }
}
