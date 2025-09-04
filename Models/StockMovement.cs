using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class StockMovement
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public string MovementType { get; set; } = string.Empty; // Entry, Exit, Sale, Return, Adjustment
        
        [Required]
        public int Quantity { get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;
        
        [StringLength(500)]
        public string? Note { get; set; }
        
        // Navigation properties
        public virtual Product Product { get; set; } = null!;
    }
}
