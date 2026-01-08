using System.ComponentModel.DataAnnotations;

namespace PayOsDemo.Models;

public class Wallet
{
    [Key]
    public int WalletId { get; set; }

    public int BalanceCoin { get; set; } = 0;
}
