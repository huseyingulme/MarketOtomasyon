using MarketOtomasyon.Data;
using MarketOtomasyon.Models;

namespace MarketOtomasyon.Services
{
    public static class NumeratorService
    {
        public static string GetNextReceiptNumber()
        {
            using var context = new MarketDbContext();
            
            // Numaratör tablosunu kontrol et, yoksa oluştur
            var numerator = context.Numerators.FirstOrDefault();
            if (numerator == null)
            {
                numerator = new Numerator { LastReceiptNumber = 0 };
                context.Numerators.Add(numerator);
            }

            // Fiş numarasını artır
            numerator.LastReceiptNumber++;
            numerator.UpdatedAt = DateTime.Now;
            context.SaveChanges();

            // Format: YYYYMMDD-XXXX
            var datePrefix = DateTime.Now.ToString("yyyyMMdd");
            var numberSuffix = numerator.LastReceiptNumber.ToString("D4");
            
            return $"{datePrefix}-{numberSuffix}";
        }
    }
}
