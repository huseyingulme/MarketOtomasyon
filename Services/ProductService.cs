using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MarketOtomasyon.Services
{
    public class ProductService : IProductService
    {
        private readonly MarketDbContext _context;

        public ProductService(MarketDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public List<Product> GetAllActiveProducts()
        {
            try
            {
                return _context.Products
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllActiveProducts hatası: {ex.Message}");
                return new List<Product>();
            }
        }

        public List<Product> SearchProducts(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return GetAllActiveProducts();

                return _context.Products
                    .Where(p => p.IsActive && 
                               (p.Name.Contains(searchTerm) || 
                                p.Barcode.Contains(searchTerm) || 
                                (p.Description != null && p.Description.Contains(searchTerm))))
                    .OrderBy(p => p.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchProducts hatası: {ex.Message}");
                return new List<Product>();
            }
        }

        public Product GetProductById(int id)
        {
            try
            {
                return _context.Products.FirstOrDefault(p => p.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProductById hatası: {ex.Message}");
                return null;
            }
        }

        public bool AddProduct(Product product)
        {
            try
            {
                product.IsActive = true;
                product.CreatedAt = DateTime.Now;
                _context.Products.Add(product);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddProduct hatası: {ex.Message}");
                return false;
            }
        }

        public bool UpdateProduct(Product product)
        {
            try
            {
                var existingProduct = _context.Products.FirstOrDefault(p => p.Id == product.Id);
                if (existingProduct == null)
                    return false;

                existingProduct.Name = product.Name;
                existingProduct.Barcode = product.Barcode;
                existingProduct.Description = product.Description;
                existingProduct.PurchasePrice = product.PurchasePrice;
                existingProduct.SalePrice = product.SalePrice;
                existingProduct.Stock = product.Stock;
                existingProduct.Unit = product.Unit;
                existingProduct.UpdatedAt = DateTime.Now;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateProduct hatası: {ex.Message}");
                return false;
            }
        }

        public bool DeleteProduct(int id)
        {
            try
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return false;

                product.IsActive = false;
                product.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteProduct hatası: {ex.Message}");
                return false;
            }
        }

        public void AddTestProducts()
        {
            try
            {
                // Eğer zaten test ürünleri varsa ekleme
                if (_context.Products.Any())
                    return;

                var testProducts = new List<Product>
                {
                    new Product
                    {
                        Barcode = "1234567890",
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
                        Barcode = "0987654321",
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
                        Barcode = "1122334455",
                        Name = "Peynir",
                        Description = "Beyaz peynir",
                        PurchasePrice = 25.00m,
                        SalePrice = 35.00m,
                        Stock = 15,
                        Unit = "Kg",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Barcode = "5566778899",
                        Name = "Su",
                        Description = "Doğal kaynak suyu",
                        PurchasePrice = 1.50m,
                        SalePrice = 2.50m,
                        Stock = 100,
                        Unit = "Litre",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                _context.Products.AddRange(testProducts);
                _context.SaveChanges();
                Console.WriteLine("Test ürünleri başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddTestProducts hatası: {ex.Message}");
            }
        }
    }
}
