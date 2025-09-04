using MarketOtomasyon.Models;
using System.Collections.Generic;

namespace MarketOtomasyon.Services
{
    public interface IProductService
    {
        List<Product> GetAllActiveProducts();
        List<Product> SearchProducts(string searchTerm);
        Product GetProductById(int id);
        bool AddProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(int id);
        void AddTestProducts();
    }
}
