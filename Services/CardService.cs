using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketOtomasyon.Services
{
    public static class CardService
    {
        public static async Task<(bool success, Card? card, string? error)> RegisterCardAsync(string kartNumarasi, string? sahipAdi, decimal baslangicBakiye, bool aktifMi, int userId)
        {
            if (string.IsNullOrWhiteSpace(kartNumarasi)) return (false, null, "Kart okunamadı. Lütfen tekrar deneyin.");
            if (baslangicBakiye < 0) return (false, null, "Geçersiz bakiye.");

            try
            {
                using var context = new MarketDbContext();
                using var tx = await context.Database.BeginTransactionAsync();

                var exists = await context.Cards.AnyAsync(c => c.KartNumarasi == kartNumarasi);
                if (exists) return (false, null, "Bu kart zaten kayıtlı.");

                var card = new Card
                {
                    KartNumarasi = kartNumarasi,
                    SahipAdi = sahipAdi,
                    Bakiye = 0m,
                    AktifMi = aktifMi,
                    OlusturmaTarihi = DateTime.Now
                };
                context.Cards.Add(card);
                await context.SaveChangesAsync();

                if (baslangicBakiye > 0)
                {
                    card.Bakiye += baslangicBakiye;
                    context.CardMovements.Add(new CardMovement
                    {
                        KartId = card.Id,
                        Tutar = baslangicBakiye,
                        HareketTipi = "Yukleme",
                        KullaniciId = userId,
                        Aciklama = "Başlangıç bakiyesi",
                        TarihSaat = DateTime.Now
                    });
                    await context.SaveChangesAsync();
                }

                await tx.CommitAsync();

                LogService.LogActivity(userId, $"Kart tanımlandı: {MaskingHelper.MaskCardId(kartNumarasi)}");
                return (true, card, null);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart tanımlama hatası: {ex.Message}", userId);
                return (false, null, "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }

        public static async Task<(bool success, Card? card, string? error)> ReadCardOrErrorAsync()
        {
            var (ok, cardId, error) = await CardReaderService.ReadCardAsync();
            if (!ok || string.IsNullOrWhiteSpace(cardId)) return (false, null, error ?? "Kart okunamadı. Lütfen tekrar deneyin.");

            using var context = new MarketDbContext();
            var card = await context.Cards.FirstOrDefaultAsync(c => c.KartNumarasi == cardId);
            if (card == null) return (false, null, "Kart bulunamadı.");
            return (true, card, null);
        }

        public static async Task<(bool success, Card? card, decimal newBalance, string? error)> LoadBalanceAsync(int cardId, decimal amount, int userId, string? aciklama = null)
        {
            if (amount <= 0) return (false, null, 0m, "Yüklenecek tutar 0’dan büyük olmalıdır.");

            try
            {
                using var context = new MarketDbContext();
                using var tx = await context.Database.BeginTransactionAsync();

                var card = await context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
                if (card == null) return (false, null, 0m, "Kart bulunamadı.");
                if (!card.AktifMi) return (false, null, 0m, "Kart pasif durumda.");

                card.Bakiye += amount;
                context.CardMovements.Add(new CardMovement
                {
                    KartId = card.Id,
                    Tutar = amount,
                    HareketTipi = "Yukleme",
                    KullaniciId = userId,
                    Aciklama = aciklama,
                    TarihSaat = DateTime.Now
                });

                await context.SaveChangesAsync();
                await tx.CommitAsync();

                LogService.LogActivity(userId, $"Kart yükleme: {MaskingHelper.MaskCardId(card.KartNumarasi)} +{amount:N2}");
                return (true, card, card.Bakiye, null);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart yükleme hatası: {ex.Message}", userId);
                return (false, null, 0m, "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }

        public static async Task<(bool success, string? error)> SpendWithCardAsync(int cardId, decimal amount, int userId, int saleId, string? aciklama = null)
        {
            if (amount <= 0) return (false, "Geçersiz tutar.");
            try
            {
                using var context = new MarketDbContext();
                using var tx = await context.Database.BeginTransactionAsync();

                // Concurrency-safe balance decrement
                var affected = await context.Database.ExecuteSqlRawAsync(
                    "UPDATE Cards SET Bakiye = Bakiye - {0} WHERE Id = {1} AND AktifMi = 1 AND Bakiye >= {0}",
                    amount, cardId);

                if (affected != 1)
                {
                    await tx.RollbackAsync();
                    return (false, "Yetersiz bakiye.");
                }

                context.CardMovements.Add(new CardMovement
                {
                    KartId = cardId,
                    Tutar = -amount,
                    HareketTipi = "Harcama",
                    KullaniciId = userId,
                    IlgiliSatisId = saleId,
                    Aciklama = aciklama,
                    TarihSaat = DateTime.Now
                });

                await context.SaveChangesAsync();
                await tx.CommitAsync();
                LogService.LogActivity(userId, $"Kart harcama: CardId={cardId} -{amount:N2} SatisId={saleId}");
                return (true, null);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart harcama hatası: {ex.Message}", userId);
                return (false, "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }

        public static async Task<(bool success, string? error)> SetCardStatusAsync(int cardId, bool aktifMi, int userId)
        {
            try
            {
                using var context = new MarketDbContext();
                var card = await context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
                if (card == null) return (false, "Kart bulunamadı.");

                card.AktifMi = aktifMi;
                await context.SaveChangesAsync();

                var status = aktifMi ? "aktif" : "pasif";
                LogService.LogActivity(userId, $"Kart durumu değiştirildi: {MaskingHelper.MaskCardId(card.KartNumarasi)} -> {status}");
                return (true, null);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart durumu değiştirme hatası: {ex.Message}", userId);
                return (false, "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }

        public static async Task<Card?> GetCardByIdAsync(int cardId)
        {
            try
            {
                using var context = new MarketDbContext();
                return await context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
            }
            catch
            {
                return null;
            }
        }
    }
}


