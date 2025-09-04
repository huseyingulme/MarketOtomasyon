using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using Microsoft.EntityFrameworkCore;

namespace MarketOtomasyon
{
    public static class DatabaseSetup
    {
        public static void InitializeDatabase()
        {
            try
            {
                using (var context = new MarketDbContext())
                {
                    // Veritabanını oluştur
                    context.Database.EnsureCreated();
                    
                    // Test verileri ekle - her tablo için ayrı try-catch
                    try
                    {
                        if (!context.Users.Any())
                        {
                            AddTestUsers(context);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Users tablosu hatası: {ex.Message}");
                    }
                    
                    try
                    {
                        if (!context.Products.Any())
                        {
                            AddTestProducts(context);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Products tablosu hatası: {ex.Message}");
                    }
                    
                    try
                    {
                        if (!context.Cards.Any())
                        {
                            AddTestCards(context);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Cards tablosu hatası: {ex.Message}");
                    }
                    
                    try
                    {
                        if (!context.Numerators.Any())
                        {
                            AddTestNumerators(context);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Numerators tablosu hatası: {ex.Message}");
                    }
                    
                    try
                    {
                        context.SaveChanges();
                        Console.WriteLine("Veritabanı başarıyla oluşturuldu ve test verileri eklendi!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"SaveChanges hatası: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Veritabanı oluşturulurken hata: {ex.Message}");
                // Hata durumunda sessizce devam et, crash yapma
            }
        }

        private static void AddTestUsers(MarketDbContext context)
        {
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = PasswordService.HashPassword("admin123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            
            var cashierUser = new User
            {
                Username = "kasiyer",
                PasswordHash = PasswordService.HashPassword("kasiyer123"),
                Role = "Cashier",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            
            context.Users.AddRange(adminUser, cashierUser);
        }

        private static void AddTestProducts(MarketDbContext context)
        {
            var products = new List<Product>
            {
                new Product
                {
                    Barcode = "1234567890123",
                    Name = "Ekmek",
                    Description = "Taze günlük ekmek",
                    PurchasePrice = 2.50m,
                    SalePrice = 3.00m,
                    Stock = 50,
                    Unit = "Adet",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Barcode = "1234567890124",
                    Name = "Süt",
                    Description = "Günlük taze süt",
                    PurchasePrice = 8.00m,
                    SalePrice = 10.00m,
                    Stock = 30,
                    Unit = "Litre",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Barcode = "1234567890125",
                    Name = "Elma",
                    Description = "Taze elma",
                    PurchasePrice = 12.00m,
                    SalePrice = 15.00m,
                    Stock = 100,
                    Unit = "Kg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Barcode = "1234567890126",
                    Name = "Su",
                    Description = "Doğal kaynak suyu",
                    PurchasePrice = 1.00m,
                    SalePrice = 1.50m,
                    Stock = 200,
                    Unit = "Litre",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Barcode = "1234567890127",
                    Name = "Çikolata",
                    Description = "Sütlü çikolata",
                    PurchasePrice = 5.00m,
                    SalePrice = 7.00m,
                    Stock = 80,
                    Unit = "Adet",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            };
            
            context.Products.AddRange(products);
        }



        private static void AddTestCards(MarketDbContext context)
        {
            var cards = new List<Card>
            {
                new Card
                {
                    KartNumarasi = "1234567890123456",
                    SahipAdi = "Test Kartı 1",
                    Bakiye = 100.00m,
                    AktifMi = true,
                    OlusturmaTarihi = DateTime.Now
                },
                new Card
                {
                    KartNumarasi = "9876543210987654",
                    SahipAdi = "Test Kartı 2",
                    Bakiye = 50.00m,
                    AktifMi = true,
                    OlusturmaTarihi = DateTime.Now
                }
            };
            
            context.Cards.AddRange(cards);
        }

        private static void AddTestNumerators(MarketDbContext context)
        {
            var numerator = new Numerator
            {
                LastReceiptNumber = 1,
                UpdatedAt = DateTime.Now
            };
            
            context.Numerators.Add(numerator);
        }
    }
}
