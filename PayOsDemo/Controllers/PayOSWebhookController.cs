using Microsoft.AspNetCore.Mvc;
using PayOsDemo.Contract;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PayOsDemo.Data;

namespace PayOsDemo.Controllers;

[ApiController]
[Route("api/payos")]
public class PayOSWebhookController : ControllerBase
{
    private readonly IPayOsService _payos;
    private readonly ICoinService _coinService;
    private readonly AppDbContext _db;

    public PayOSWebhookController(IPayOsService payos, ICoinService coinService, AppDbContext db)
    {
        _payos = payos;
        _coinService = coinService;
        _db = db;
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook([FromBody] JsonElement body)
    {
        if (!body.TryGetProperty("data", out var dataEl))
            return BadRequest("Missing data");

        if (!body.TryGetProperty("signature", out var sigEl))
            return BadRequest("Missing signature");

        var signature = sigEl.GetString() ?? "";

        var data = JsonSerializer.Deserialize<Dictionary<string, object?>>(dataEl.GetRawText())
                  ?? new Dictionary<string, object?>();

        if (!_payos.VerifyWebhookSignature(data, signature))
            return Unauthorized("Invalid signature");

        var orderCode = data.TryGetValue("orderCode", out var oc) ? oc?.ToString() : null;
        if (string.IsNullOrWhiteSpace(orderCode))
            orderCode = data.TryGetValue("description", out var des) ? des?.ToString() : null;

        if (string.IsNullOrWhiteSpace(orderCode))
            return BadRequest("Missing orderCode/description");

      
        var amountStr = data.TryGetValue("amount", out var am) ? am?.ToString() : null;
        if (!int.TryParse(amountStr, out var paidAmount))
            return BadRequest("Missing/invalid amount");

      
        var status = data.TryGetValue("status", out var st) ? st?.ToString() : null;
        if (!string.Equals(status, "PAID", StringComparison.OrdinalIgnoreCase))
            return Ok(new { ok = true, ignored = true, status });

       
        var tx = await _db.Transactions.FirstOrDefaultAsync(x => x.OrderCode == orderCode);
        if (tx == null) return Ok(new { ok = true, ignored = true, reason = "tx_not_found" });

        var expected = (int)tx.AmountMoney;
        if (paidAmount != expected)
            return Ok(new { ok = true, ignored = true, reason = "amount_mismatch", paidAmount, expected });

      
        await _coinService.ConfirmPaidAsync(orderCode);

        return Ok(new { ok = true });
    }
}
