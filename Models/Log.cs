using System.ComponentModel.DataAnnotations;

namespace MarketOtomasyon.Models
{
    public class Log
    {
        public int Id { get; set; }
        
        [Required]
        public string LogType { get; set; } = string.Empty; // Info, Error, Warning
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public int? UserId { get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual User? User { get; set; }
    }
}
