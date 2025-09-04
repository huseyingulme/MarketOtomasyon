using MarketOtomasyon.Models;

namespace MarketOtomasyon.Services
{
    public interface ISalesService
    {
        Task<(bool success, int saleId, string? error)> CreateSaleAsync(Sale sale, List<SaleItem> items);
        Task<List<Sale>> GetPendingSalesAsync();
        Task<bool> CompletePendingSaleAsync(int saleId);
        Task<bool> CancelPendingSaleAsync(int saleId);
        Task<string> GenerateReceiptNumberAsync();
        Task<bool> TestDatabaseConnectionAsync();
    }
}
