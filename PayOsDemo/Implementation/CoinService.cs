using Microsoft.EntityFrameworkCore;
using Npgsql;
using PayOsDemo.Contract;
using PayOsDemo.Data;
using PayOsDemo.DTOs;
using PayOsDemo.Models;

namespace PayOsDemo.Implementation
{
    public class CoinService : ICoinService
    {
        private readonly AppDbContext _db;
        private readonly IPayOsService _payos;

        public CoinService(AppDbContext db, IPayOsService payos)
        {
            _db = db;
            _payos = payos;
        }

        public async Task<string> CreateTopupAsync(CreateTopupRequestDto req)
        {
            var wallet = await _db.Wallets
                .FirstOrDefaultAsync(x => x.WalletId == req.WalletId)
                ?? throw new Exception("Wallet not found");

            var pack = await _db.CoinPackages
                .FirstOrDefaultAsync(x => x.CoinPackageId == req.CoinPackageId)
                ?? throw new Exception("Coin package not found");

            var orderCode = Random.Shared.Next(0, 1_000_000).ToString("D6");

            var tx = new Transaction
            {
                WalletId = wallet.WalletId,
                AmountCoin = pack.Coin,
                AmountMoney = pack.Money,
                OrderCode = orderCode,      
                Status = "PENDING",
                Description = $"Topup wallet {wallet.WalletId}"
            };

            _db.Transactions.Add(tx);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg && pg.SqlState == "23505")
            {
                throw new Exception("OrderCode trùng, thử lại");
            }

            return await _payos.CreatePaymentLinkAsync(
                amountVnd: (int)pack.Money,
                orderCode: orderCode, 
                description: orderCode
            );
        }

        public async Task ConfirmPaidAsync(string orderCode)
        {
            var tx = await _db.Transactions
                .FirstOrDefaultAsync(x => x.OrderCode == orderCode)
                ?? throw new Exception("Transaction not found");

            if (tx.Status == "PAID") return;

            var wallet = await _db.Wallets
                .FirstAsync(w => w.WalletId == tx.WalletId);

            wallet.BalanceCoin += tx.AmountCoin;
            tx.Status = "PAID";

            await _db.SaveChangesAsync();
        }
    }
}
