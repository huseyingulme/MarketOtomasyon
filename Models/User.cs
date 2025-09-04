using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public string Role { get; set; } = string.Empty; // Admin, Kasiyer
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Admin kontrolü için özellik
        public bool IsAdmin => Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        
        // Navigation properties
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
    }
}
