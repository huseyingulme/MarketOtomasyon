using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Barcode { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public decimal PurchasePrice { get; set; }
        
        public decimal SalePrice { get; set; }
        
        public int Stock { get; set; }
        
        public string? Unit { get; set; } = "Adet"; // Adet, Kg, Lt, vb.
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
        public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    }
}
