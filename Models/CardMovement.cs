using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class CardMovement
    {
        public int Id { get; set; }

        [Required]
        public int KartId { get; set; }

        [Required]
        public decimal Tutar { get; set; }

        [Required]
        [MaxLength(20)]
        public string HareketTipi { get; set; } = string.Empty; // Yukleme | Harcama

        public int? IlgiliSatisId { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [MaxLength(300)]
        public string? Aciklama { get; set; }

        [Required]
        public DateTime TarihSaat { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Card Kart { get; set; } = null!;
        public virtual Sale? IlgiliSatis { get; set; }
        public virtual User Kullanici { get; set; } = null!;
    }
}


