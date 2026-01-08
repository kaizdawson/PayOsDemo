using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayOsDemo.Data;

namespace PayOsDemo.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var txs = await _db.Transactions
            .OrderByDescending(x => x.TransactionId)
            .ToListAsync();

        return Ok(txs);
    }
}
