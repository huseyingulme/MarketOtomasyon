using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketOtomasyon.Services
{
    public class SalesService : ISalesService
    {
        private readonly MarketDbContext _context;

        public SalesService(MarketDbContext context)
        {
            _context = context;
        }

        public async Task<(bool success, int saleId, string? error)> CreateSaleAsync(Sale sale, List<SaleItem> items)
        {
            try
            {
                // Validation
                if (items == null || !items.Any())
                {
                    return (false, 0, "Satış kalemleri boş olamaz.");
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Satış kaydını oluştur
                    sale.CreatedAt = DateTime.Now;
                    sale.Status = "Completed";
                    sale.SaleDate = DateTime.Now;
                    _context.Sales.Add(sale);
                    await _context.SaveChangesAsync();

                    // Satış detaylarını ekle
                    foreach (var item in items)
                    {
                        var saleItem = new SaleItem
                        {
                            SaleId = sale.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            TotalPrice = item.TotalPrice
                        };
                        
                        _context.SaleItems.Add(saleItem);

                        // Stok güncelle
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            var quantityToDeduct = (int)item.Quantity;
                            if (product.Stock < quantityToDeduct)
                            {
                                await transaction.RollbackAsync();
                                return (false, 0, $"Stok yetersiz. {product.Name} için kalan: {product.Stock}, istenen: {quantityToDeduct}");
                            }
                            product.Stock -= quantityToDeduct;
                        }
                        else
                        {
                            await transaction.RollbackAsync();
                            return (false, 0, $"Ürün bulunamadı. ID: {item.ProductId}");
                        }
                    }

                    // Kart ödemesi varsa kart bakiyesini güncelle
                    if (sale.CardId.HasValue && sale.CardAmount.HasValue)
                    {
                        var card = await _context.Cards.FindAsync(sale.CardId.Value);
                        if (card != null)
                        {
                            if (card.Bakiye < sale.CardAmount.Value)
                            {
                                await transaction.RollbackAsync();
                                return (false, 0, "Yetersiz bakiye.");
                            }
                            card.Bakiye -= sale.CardAmount.Value;

                            // Kart hareketi kaydet
                            _context.CardMovements.Add(new CardMovement
                            {
                                KartId = card.Id,
                                Tutar = -sale.CardAmount.Value,
                                HareketTipi = "Satis",
                                KullaniciId = sale.UserId,
                                Aciklama = $"Satış: {sale.ReceiptNumber}",
                                TarihSaat = DateTime.Now
                            });
                        }
                        else
                        {
                            await transaction.RollbackAsync();
                            return (false, 0, "Kart bulunamadı.");
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return (true, sale.Id, null);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Satış oluşturma hatası: {ex.Message}", sale.UserId);
                
                // İç hata detaylarını al
                var innerException = ex.InnerException;
                var errorDetails = ex.Message;
                
                while (innerException != null)
                {
                    errorDetails += $" | Inner: {innerException.Message}";
                    innerException = innerException.InnerException;
                }
                
                return (false, 0, $"Veritabanı hatası: {errorDetails}");
            }
        }

        public async Task<List<Sale>> GetPendingSalesAsync()
        {
            return await _context.Sales
                .Where(s => s.Status == "Pending")
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CompletePendingSaleAsync(int saleId)
        {
            try
            {
                var sale = await _context.Sales.FindAsync(saleId);
                if (sale != null)
                {
                    sale.Status = "Completed";
                    sale.UpdatedAt = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CancelPendingSaleAsync(int saleId)
        {
            try
            {
                var sale = await _context.Sales.FindAsync(saleId);
                if (sale != null)
                {
                    sale.Status = "Cancelled";
                    sale.UpdatedAt = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerateReceiptNumberAsync()
        {
            try
            {
                var today = DateTime.Today;
                var count = await _context.Sales
                    .Where(s => s.SaleDate.Date == today)
                    .CountAsync();
                
                return $"F{DateTime.Now:yyyyMMdd}{count + 1:D4}";
            }
            catch (Exception ex)
            {
                LogService.LogError($"Fiş numarası oluşturma hatası: {ex.Message}", 0);
                return $"F{DateTime.Now:yyyyMMdd}0001";
            }
        }

        public async Task<bool> TestDatabaseConnectionAsync()
        {
            try
            {
                // Veritabanı bağlantısını test et
                await _context.Database.CanConnectAsync();
                
                // Sales tablosunu kontrol et
                var salesCount = await _context.Sales.CountAsync();
                
                // Products tablosunu kontrol et
                var productsCount = await _context.Products.CountAsync();
                
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogError($"Veritabanı bağlantı testi hatası: {ex.Message}", 0);
                return false;
            }
        }
    }
}
