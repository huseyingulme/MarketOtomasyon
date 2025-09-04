using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace MarketOtomasyon.Services
{
    public static class ReportService
    {
        public static class Statistics
        {
            public static async Task<Dictionary<string, object>> GetDashboardStats()
            {
                using var context = new MarketDbContext();
                var stats = new Dictionary<string, object>();

                try
                {
                    // Bugünkü satışlar
                    var today = DateTime.Today;
                    var todaySales = await context.Sales
                        .Where(s => s.SaleDate.Date == today && s.IsActive)
                        .ToListAsync();

                    stats["TodaySalesCount"] = todaySales.Count;
                    stats["TodaySalesAmount"] = todaySales.Sum(s => s.TotalAmount);

                    // Aylık satışlar
                    var monthStart = new DateTime(today.Year, today.Month, 1);
                    var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                    var monthSales = await context.Sales
                        .Where(s => s.SaleDate >= monthStart && s.SaleDate <= monthEnd && s.IsActive)
                        .ToListAsync();

                    stats["MonthSalesCount"] = monthSales.Count;
                    stats["MonthSalesAmount"] = monthSales.Sum(s => s.TotalAmount);

                    // Toplam ürün sayısı
                    stats["TotalProducts"] = await context.Products.CountAsync(p => p.IsActive);

                    // Düşük stok ürünleri
                    stats["LowStockProducts"] = await context.Products.CountAsync(p => p.IsActive && p.Stock <= 0);

                    // Toplam müşteri sayısı
        

                    // Aktif kullanıcı sayısı
                    stats["ActiveUsers"] = await context.Users.CountAsync(u => u.IsActive);
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Dashboard istatistikleri alınırken hata: {ex.Message}");
                }

                return stats;
            }
        }

        public static class SalesReport
        {
            public static async Task<DataTable> GetDailySalesReport(DateTime date)
            {
                using var context = new MarketDbContext();
                var dt = new DataTable();

                try
                {
                    var sales = await context.Sales
                        .Include(s => s.User)
                        .Where(s => s.SaleDate.Date == date.Date && s.IsActive)
                        .OrderByDescending(s => s.SaleDate)
                        .ToListAsync();

                    dt.Columns.Add("Satış ID", typeof(int));
                    dt.Columns.Add("Tarih", typeof(string));
                    dt.Columns.Add("Kasiyer", typeof(string));
                    dt.Columns.Add("Toplam Tutar", typeof(decimal));
                    dt.Columns.Add("Ödeme Yöntemi", typeof(string));
                    dt.Columns.Add("Ödenen", typeof(decimal));
                    dt.Columns.Add("Para Üstü", typeof(decimal));

                    foreach (var sale in sales)
                    {
                        dt.Rows.Add(
                            sale.Id,
                            sale.SaleDate.ToString("dd.MM.yyyy HH:mm"),
                            sale.User?.Username ?? "Bilinmiyor",
                            sale.TotalAmount,
                            sale.PaymentMethod,
                            sale.PaidAmount,
                            sale.ChangeAmount
                        );
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Günlük satış raporu oluşturulurken hata: {ex.Message}");
                }

                return dt;
            }

            public static async Task<DataTable> GetMonthlySalesReport(int year, int month)
            {
                using var context = new MarketDbContext();
                var dt = new DataTable();

                try
                {
                    var startDate = new DateTime(year, month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);

                    var sales = await context.Sales
                        .Include(s => s.User)
                        .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.IsActive)
                        .OrderByDescending(s => s.SaleDate)
                        .ToListAsync();

                    dt.Columns.Add("Satış ID", typeof(int));
                    dt.Columns.Add("Tarih", typeof(string));
                    dt.Columns.Add("Kasiyer", typeof(string));
                    dt.Columns.Add("Toplam Tutar", typeof(decimal));
                    dt.Columns.Add("Ödeme Yöntemi", typeof(string));
                    dt.Columns.Add("Ödenen", typeof(decimal));
                    dt.Columns.Add("Para Üstü", typeof(decimal));

                    foreach (var sale in sales)
                    {
                        dt.Rows.Add(
                            sale.Id,
                            sale.SaleDate.ToString("dd.MM.yyyy HH:mm"),
                            sale.User?.Username ?? "Bilinmiyor",
                            sale.TotalAmount,
                            sale.PaymentMethod,
                            sale.PaidAmount,
                            sale.ChangeAmount
                        );
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Aylık satış raporu oluşturulurken hata: {ex.Message}");
                }

                return dt;
            }
        }

        public static class StockReport
        {
            public static async Task<DataTable> GetLowStockReport()
            {
                using var context = new MarketDbContext();
                var dt = new DataTable();

                try
                {
                    var products = await context.Products
                        .Where(p => p.IsActive && p.Stock <= 0)
                        .OrderBy(p => p.Stock)
                        .ToListAsync();

                    dt.Columns.Add("Ürün ID", typeof(int));
                    dt.Columns.Add("Barkod", typeof(string));
                    dt.Columns.Add("Ürün Adı", typeof(string));
                    dt.Columns.Add("Mevcut Stok", typeof(int));
                    dt.Columns.Add("Satış Fiyatı", typeof(decimal));
                    dt.Columns.Add("Durum", typeof(string));

                    foreach (var product in products)
                    {
                        var status = product.Stock == 0 ? "Tükendi" : "Düşük Stok";
                        dt.Rows.Add(
                            product.Id,
                            product.Barcode,
                            product.Name,
                            product.Stock,
                            product.SalePrice,
                            status
                        );
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Düşük stok raporu oluşturulurken hata: {ex.Message}");
                }

                return dt;
            }

            public static async Task<DataTable> GetStockMovementReport(DateTime startDate, DateTime endDate)
            {
                using var context = new MarketDbContext();
                var dt = new DataTable();

                try
                {
                    var movements = await context.StockMovements
                        .Include(sm => sm.Product)
                        .Where(sm => sm.Date >= startDate && sm.Date <= endDate)
                        .OrderByDescending(sm => sm.Date)
                        .ToListAsync();

                    dt.Columns.Add("Hareket ID", typeof(int));
                    dt.Columns.Add("Tarih", typeof(string));
                    dt.Columns.Add("Ürün", typeof(string));
                    dt.Columns.Add("Hareket Tipi", typeof(string));
                    dt.Columns.Add("Miktar", typeof(int));
                    dt.Columns.Add("Not", typeof(string));

                    foreach (var movement in movements)
                    {
                        var movementType = movement.MovementType switch
                        {
                            "Entry" => "Giriş",
                            "Exit" => "Çıkış",
                            "Adjustment" => "Düzeltme",
                            _ => movement.MovementType
                        };

                        dt.Rows.Add(
                            movement.Id,
                            movement.Date.ToString("dd.MM.yyyy HH:mm"),
                            movement.Product?.Name ?? "Bilinmiyor",
                            movementType,
                            Math.Abs(movement.Quantity),
                            movement.Note ?? ""
                        );
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Stok hareket raporu oluşturulurken hata: {ex.Message}");
                }

                return dt;
            }
        }
    }
}
