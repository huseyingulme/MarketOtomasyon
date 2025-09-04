using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class Sale
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string ReceiptNumber { get; set; } = string.Empty;
        
        public int UserId { get; set; }
        
        public decimal TotalAmount { get; set; }
        
        public decimal Discount { get; set; } = 0;
        
        public decimal TaxAmount { get; set; } = 0;
        
        public decimal NetAmount { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string PaymentType { get; set; } = "Nakit"; // Nakit, Kart, Nakit+Kart
        
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = "Nakit"; // POS için ek özellik
        
        public decimal PaidAmount { get; set; } = 0; // POS için ek özellik
        
        public decimal ChangeAmount { get; set; } = 0; // POS için ek özellik
        
        public DateTime SaleDate { get; set; } = DateTime.Now;
        
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Completed"; // Completed, Pending, Cancelled, Returned
        
        public bool IsActive { get; set; } = true; // POS için ek özellik
        
        public string? Note { get; set; }
        

        
        // Company Card payment support
        public int? CardId { get; set; }
        public decimal? CardAmount { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;

        public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
        public virtual Card? Card { get; set; }
    }
}
