using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayOsDemo.Data;

namespace PayOsDemo.Controllers;

[ApiController]
[Route("api/wallets")]
public class WalletsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WalletsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var wallets = await _db.Wallets
            .OrderBy(x => x.WalletId)
            .ToListAsync();

        return Ok(wallets);
    }
}
