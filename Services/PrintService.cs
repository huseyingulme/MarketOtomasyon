using MarketOtomasyon.Models;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;

namespace MarketOtomasyon.Services
{
    public static class PrintService
    {
        public static void PrintReceipt(Sale sale, List<SaleItem> items)
        {
            try
            {
                var printDocument = new PrintDocument();
                printDocument.PrintPage += (sender, e) => PrintPage(sender, e, sale, items);
                
                // Varsayılan yazıcıyı kullan
                printDocument.Print();
                
                LogService.LogInfo($"Fiş yazdırıldı: {sale.ReceiptNumber}");
            }
            catch (Exception ex)
            {
                LogService.LogError($"Fiş yazdırma hatası: {ex.Message}");
                MessageBox.Show("Fiş yazdırılırken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static async Task<bool> PrintReceiptAsync(object receiptData)
        {
            try
            {
                // ReceiptData'dan gerekli bilgileri çıkar
                var receiptNumber = receiptData.GetType().GetProperty("ReceiptNumber")?.GetValue(receiptData)?.ToString();
                var saleDate = (DateTime)receiptData.GetType().GetProperty("SaleDate")?.GetValue(receiptData);
                var cashier = receiptData.GetType().GetProperty("Cashier")?.GetValue(receiptData)?.ToString();
                var paymentType = receiptData.GetType().GetProperty("PaymentType")?.GetValue(receiptData)?.ToString();
                var items = (List<SaleItem>)receiptData.GetType().GetProperty("Items")?.GetValue(receiptData);
                var totalAmount = (decimal)receiptData.GetType().GetProperty("TotalAmount")?.GetValue(receiptData);
                var paidAmount = (decimal)receiptData.GetType().GetProperty("PaidAmount")?.GetValue(receiptData);
                var changeAmount = (decimal)receiptData.GetType().GetProperty("ChangeAmount")?.GetValue(receiptData);

                // Sale objesi oluştur
                var sale = new Sale
                {
                    ReceiptNumber = receiptNumber,
                    SaleDate = saleDate,
                    TotalAmount = totalAmount,
                    NetAmount = totalAmount,
                    PaymentType = paymentType,
                    PaidAmount = paidAmount,
                    ChangeAmount = changeAmount
                };

                // Mevcut PrintReceipt metodunu çağır
                PrintReceipt(sale, items);
                
                LogService.LogInfo($"Fiş yazdırıldı: {receiptNumber}");
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogError($"Fiş yazdırma hatası: {ex.Message}");
                return false;
            }
        }

        public static void PrintReceipt(List<SaleItem> items, User user, decimal totalAmount, decimal paidAmount, decimal changeAmount)
        {
            try
            {
                var printDocument = new PrintDocument();
                printDocument.PrintPage += (sender, e) => PrintReceiptPage(sender, e, items, user, totalAmount, paidAmount, changeAmount);
                
                // Varsayılan yazıcıyı kullan
                printDocument.Print();
                
                LogService.LogInfo($"Fiş yazdırıldı: {DateTime.Now:yyyyMMddHHmmss}");
            }
            catch (Exception ex)
            {
                LogService.LogError($"Fiş yazdırma hatası: {ex.Message}");
                MessageBox.Show("Fiş yazdırılırken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PrintReceiptPage(object sender, PrintPageEventArgs e, List<SaleItem> items, User user, decimal totalAmount, decimal paidAmount, decimal changeAmount)
        {
            var graphics = e.Graphics;
            var font = new Font("Consolas", 10);
            var boldFont = new Font("Consolas", 12, FontStyle.Bold);
            var titleFont = new Font("Consolas", 14, FontStyle.Bold);
            
            var yPosition = 10;
            var leftMargin = 10;
            var pageWidth = e.PageBounds.Width - 20;

            // Başlık
            var title = "MARKET OTOMASYON";
            var titleSize = graphics.MeasureString(title, titleFont);
            var titleX = (pageWidth - titleSize.Width) / 2;
            graphics.DrawString(title, titleFont, Brushes.Black, leftMargin + titleX, yPosition);
            yPosition += 30;

            // Fiş bilgileri
            graphics.DrawString($"Fiş No: {DateTime.Now:yyyyMMddHHmmss}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 20;
            graphics.DrawString($"Tarih: {DateTime.Now:dd/MM/yyyy HH:mm}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 20;
            graphics.DrawString($"Kasiyer: {user?.Username ?? "Bilinmeyen"}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 30;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 20;

            // Ürün başlıkları
            graphics.DrawString("Ürün", boldFont, Brushes.Black, leftMargin, yPosition);
            graphics.DrawString("Miktar", boldFont, Brushes.Black, leftMargin + 200, yPosition);
            graphics.DrawString("Fiyat", boldFont, Brushes.Black, leftMargin + 280, yPosition);
            graphics.DrawString("Toplam", boldFont, Brushes.Black, leftMargin + 360, yPosition);
            yPosition += 25;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 10;

            // Ürünler
            foreach (var item in items)
            {
                var productName = item.Product?.Name.Length > 25 ? item.Product.Name.Substring(0, 22) + "..." : item.Product?.Name ?? "";
                graphics.DrawString(productName, font, Brushes.Black, leftMargin, yPosition);
                graphics.DrawString(item.Quantity.ToString(), font, Brushes.Black, leftMargin + 200, yPosition);
                graphics.DrawString(item.UnitPrice.ToString("C2"), font, Brushes.Black, leftMargin + 280, yPosition);
                graphics.DrawString(item.TotalPrice.ToString("C2"), font, Brushes.Black, leftMargin + 360, yPosition);
                yPosition += 20;
            }

            yPosition += 10;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 20;

            // Toplamlar
            graphics.DrawString($"Ara Toplam: {totalAmount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            graphics.DrawString($"KDV (%18): {(totalAmount * 0.18m):C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            graphics.DrawString($"Genel Toplam: {(totalAmount * 1.18m):C2}", boldFont, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            graphics.DrawString($"Ödenen: {paidAmount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            graphics.DrawString($"Para Üstü: {changeAmount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 30;

            // Alt bilgi
            graphics.DrawString("Teşekkür ederiz!", titleFont, Brushes.Black, leftMargin + 50, yPosition);
            yPosition += 30;
            graphics.DrawString("İyi günler dileriz.", font, Brushes.Black, leftMargin + 60, yPosition);
        }

        private static void PrintPage(object sender, PrintPageEventArgs e, Sale sale, List<SaleItem> items)
        {
            var graphics = e.Graphics;
            var font = new Font("Consolas", 10);
            var boldFont = new Font("Consolas", 12, FontStyle.Bold);
            var titleFont = new Font("Consolas", 14, FontStyle.Bold);
            
            var yPosition = 10;
            var leftMargin = 10;
            var pageWidth = e.PageBounds.Width - 20;

            // Başlık
            var title = "MARKET OTOMASYON";
            var titleSize = graphics.MeasureString(title, titleFont);
            var titleX = (pageWidth - titleSize.Width) / 2;
            graphics.DrawString(title, titleFont, Brushes.Black, leftMargin + titleX, yPosition);
            yPosition += 30;

            // Fiş bilgileri
            graphics.DrawString($"Fiş No: {sale.ReceiptNumber}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 20;
            graphics.DrawString($"Tarih: {sale.SaleDate:dd/MM/yyyy HH:mm}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 20;
            graphics.DrawString($"Kasiyer: {sale.User?.Username ?? "Bilinmeyen"}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 30;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 20;

            // Ürün başlıkları
            graphics.DrawString("Ürün", boldFont, Brushes.Black, leftMargin, yPosition);
            graphics.DrawString("Miktar", boldFont, Brushes.Black, leftMargin + 200, yPosition);
            graphics.DrawString("Fiyat", boldFont, Brushes.Black, leftMargin + 280, yPosition);
            graphics.DrawString("Toplam", boldFont, Brushes.Black, leftMargin + 360, yPosition);
            yPosition += 25;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 10;

            // Ürünler
            foreach (var item in items)
            {
                var productName = item.ProductName.Length > 25 ? item.ProductName.Substring(0, 22) + "..." : item.ProductName;
                graphics.DrawString(productName, font, Brushes.Black, leftMargin, yPosition);
                graphics.DrawString(item.Quantity.ToString(), font, Brushes.Black, leftMargin + 200, yPosition);
                graphics.DrawString(item.UnitPrice.ToString("C2"), font, Brushes.Black, leftMargin + 280, yPosition);
                graphics.DrawString(item.TotalPrice.ToString("C2"), font, Brushes.Black, leftMargin + 360, yPosition);
                yPosition += 20;
            }

            yPosition += 10;

            // Çizgi
            graphics.DrawLine(Pens.Black, leftMargin, yPosition, leftMargin + pageWidth, yPosition);
            yPosition += 20;

            // Toplamlar
            graphics.DrawString($"Ara Toplam: {sale.TotalAmount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            
            if (sale.Discount > 0)
            {
                graphics.DrawString($"İndirim: -{sale.Discount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
                yPosition += 20;
            }

            graphics.DrawString($"KDV: {sale.TaxAmount:C2}", font, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 20;
            graphics.DrawString($"Genel Toplam: {sale.NetAmount:C2}", boldFont, Brushes.Black, leftMargin + 200, yPosition);
            yPosition += 30;

            // Ödeme türü
            graphics.DrawString($"Ödeme Türü: {sale.PaymentType}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 30;

            // Alt bilgi
            graphics.DrawString("Teşekkür ederiz!", titleFont, Brushes.Black, leftMargin + 50, yPosition);
            yPosition += 30;
            graphics.DrawString("İyi günler dileriz.", font, Brushes.Black, leftMargin + 60, yPosition);
        }

        public static void PrintSalesReport(DataTable salesData, string title)
        {
            try
            {
                var printDocument = new PrintDocument();
                printDocument.PrintPage += (sender, e) => PrintReportPage(sender, e, salesData, title);
                printDocument.Print();
                
                LogService.LogInfo($"Rapor yazdırıldı: {title}");
            }
            catch (Exception ex)
            {
                LogService.LogError($"Rapor yazdırma hatası: {ex.Message}");
                MessageBox.Show("Rapor yazdırılırken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PrintReportPage(object sender, PrintPageEventArgs e, DataTable data, string title)
        {
            var graphics = e.Graphics;
            var font = new Font("Arial", 8);
            var boldFont = new Font("Arial", 10, FontStyle.Bold);
            var titleFont = new Font("Arial", 14, FontStyle.Bold);
            
            var yPosition = 10;
            var leftMargin = 10;
            var pageWidth = e.PageBounds.Width - 20;

            // Başlık
            graphics.DrawString(title, titleFont, Brushes.Black, leftMargin, yPosition);
            yPosition += 30;

            // Tarih
            graphics.DrawString($"Tarih: {DateTime.Now:dd/MM/yyyy HH:mm}", font, Brushes.Black, leftMargin, yPosition);
            yPosition += 20;

            // Sütun başlıkları
            var columnWidth = pageWidth / data.Columns.Count;
            var xPosition = leftMargin;
            
            foreach (DataColumn column in data.Columns)
            {
                graphics.DrawString(column.ColumnName, boldFont, Brushes.Black, xPosition, yPosition);
                xPosition += columnWidth;
            }
            
            yPosition += 20;

            // Veriler
            foreach (DataRow row in data.Rows)
            {
                xPosition = leftMargin;
                foreach (var item in row.ItemArray)
                {
                    graphics.DrawString(item?.ToString() ?? "", font, Brushes.Black, xPosition, yPosition);
                    xPosition += columnWidth;
                }
                yPosition += 15;
            }
        }
    }
}
