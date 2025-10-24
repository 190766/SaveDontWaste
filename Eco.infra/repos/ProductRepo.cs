using ceo.infra.DB;
 using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ceo.infra.repos
{
    public class ProductRepo : IProductRepo
    {
        private readonly APPDB aPPDB;
        public ProductRepo(APPDB aPPDB)
        {
            this.aPPDB = aPPDB;
        }

        public async Task<bool> AddProductAsync(string name, string description,   int stock , IFormFile ImageData)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException("name");
            }
            var product = new Product
            {
                Name = name,
                Description = description,
                ImageData = ImageData,

            };
            await aPPDB.Products.AddAsync(product);
            await aPPDB.SaveChangesAsync();
            return true;
        }

        public async Task AddProductByAsync(Product product)
        {
            await aPPDB.Products.AddAsync(product);
            await aPPDB.SaveChangesAsync();
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await aPPDB.Products.FindAsync(productId);
            if (product != null)
            {
                aPPDB.Products.Remove(product);
                await aPPDB.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteProductByAsync(int id)
        {
            var product = await aPPDB.Products.FindAsync(id);
            if (product != null)
            {
                aPPDB.Products.Remove(product);
                await aPPDB.SaveChangesAsync();
            }

        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await Task.FromResult(aPPDB.Products.ToList());
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var product = await aPPDB.Products.FindAsync(id);
            return product;
        }

        public async Task<IEnumerable<object>> SearchProductsAsync(string searchTerm)
        {
            var results = aPPDB.Products
                .Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm))
                .Select(p => new { p.Id, p.Name, p.Description , p.Stock })
                .ToList();
            return await Task.FromResult(results);
        }

        public  async Task UpdateProductByAsync(Product product)
        {
            var existingProduct = await aPPDB.Products.FindAsync(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
 
                 await aPPDB.SaveChangesAsync();
            }
        }
    }
}
