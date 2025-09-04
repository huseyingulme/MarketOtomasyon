using Microsoft.EntityFrameworkCore;
using MarketOtomasyon.Models;

namespace MarketOtomasyon.Data
{
    public class MarketDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Numerator> Numerators { get; set; }
        public DbSet<Log> Logs { get; set; }

        public DbSet<Card> Cards { get; set; }
        public DbSet<CardMovement> CardMovements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLite kullanarak daha güvenilir bağlantı
            var dbPath = Path.Combine(Application.StartupPath, "MarketOtomasyon.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
            });

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(e => e.Barcode).IsUnique();
                entity.Property(e => e.Barcode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Unit).HasMaxLength(20);
                entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10,2)");
                entity.Property(e => e.SalePrice).HasColumnType("decimal(10,2)");
            });

            // Sale configuration
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasIndex(e => e.ReceiptNumber).IsUnique();
                entity.Property(e => e.ReceiptNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PaymentType).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PaymentMethod).HasMaxLength(20);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ChangeAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CardAmount).HasColumnType("decimal(18,2)");
                
                // User relationship
                entity.HasOne(e => e.User)
                      .WithMany(e => e.Sales)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
                


                // Card relationship
                entity.HasOne(e => e.Card)
                      .WithMany(e => e.Sales)
                      .HasForeignKey(e => e.CardId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // SaleItem configuration
            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.Property(e => e.Quantity).HasColumnType("decimal(10,3)");
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(10,2)");
                
                entity.HasOne(e => e.Sale)
                      .WithMany(e => e.SaleItems)
                      .HasForeignKey(e => e.SaleId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Product)
                      .WithMany(e => e.SaleItems)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // StockMovement configuration
            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.Property(e => e.MovementType).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Note).HasMaxLength(500);
                
                entity.HasOne(e => e.Product)
                      .WithMany(e => e.StockMovements)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Numerator configuration
            modelBuilder.Entity<Numerator>(entity =>
            {
                entity.Property(e => e.LastReceiptNumber).IsRequired();
            });

            // Log configuration
            modelBuilder.Entity<Log>(entity =>
            {
                entity.Property(e => e.LogType).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Message).IsRequired().HasMaxLength(1000);
                
                entity.HasOne(e => e.User)
                      .WithMany(e => e.Logs)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });



            // Card configuration
            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasIndex(e => e.KartNumarasi).IsUnique();
                entity.Property(e => e.KartNumarasi).IsRequired().HasMaxLength(64);
                entity.Property(e => e.SahipAdi).HasMaxLength(150);
                entity.Property(e => e.Bakiye).HasColumnType("decimal(18,2)").HasDefaultValue(0.00m);
                entity.Property(e => e.AktifMi).HasDefaultValue(true);
                entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // CardMovement configuration
            modelBuilder.Entity<CardMovement>(entity =>
            {
                entity.Property(e => e.Tutar).HasColumnType("decimal(18,2)");
                entity.Property(e => e.HareketTipi).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Aciklama).HasMaxLength(300);
                entity.Property(e => e.TarihSaat).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(cm => cm.Kart)
                      .WithMany(c => c.CardMovements)
                      .HasForeignKey(cm => cm.KartId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cm => cm.IlgiliSatis)
                      .WithMany()
                      .HasForeignKey(cm => cm.IlgiliSatisId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cm => cm.Kullanici)
                      .WithMany()
                      .HasForeignKey(cm => cm.KullaniciId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
