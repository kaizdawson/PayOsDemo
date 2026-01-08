using System.ComponentModel.DataAnnotations;

namespace PayOsDemo.Models;

public class Transaction
{
    [Key]
    public int TransactionId { get; set; }

    public int WalletId { get; set; }

    public int AmountCoin { get; set; }
    public decimal AmountMoney { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string OrderCode { get; set; } 

    [MaxLength(50)]
    public string Status { get; set; } = "PENDING"; 
}
