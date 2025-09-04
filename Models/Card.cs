using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class Card
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(64)]
        public string KartNumarasi { get; set; } = string.Empty;
        
        [MaxLength(150)]
        public string? SahipAdi { get; set; }
        
        [Required]
        public decimal Bakiye { get; set; } = 0.00m;
        
        [Required]
        public bool AktifMi { get; set; } = true;
        
        [Required]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<CardMovement> CardMovements { get; set; } = new List<CardMovement>();
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
