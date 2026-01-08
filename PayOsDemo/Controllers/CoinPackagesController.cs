using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayOsDemo.Data;

namespace PayOsDemo.Controllers;

[ApiController]
[Route("api/coinpackages")]
public class CoinPackagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoinPackagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var packs = await _db.CoinPackages
            .OrderBy(x => x.CoinPackageId)
            .ToListAsync();

        return Ok(packs);
    }
}
