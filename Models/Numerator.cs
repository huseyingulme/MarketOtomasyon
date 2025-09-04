namespace MarketOtomasyon.Models
{
    public class Numerator
    {
        public int Id { get; set; }
        
        public int LastReceiptNumber { get; set; } = 0;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
