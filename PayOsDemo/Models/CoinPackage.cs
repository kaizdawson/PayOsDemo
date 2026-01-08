using System.ComponentModel.DataAnnotations;

namespace PayOsDemo.Models;

public class CoinPackage
{
    [Key]
    public int CoinPackageId { get; set; }

    public int Coin { get; set; }

    public decimal Money { get; set; }
}
