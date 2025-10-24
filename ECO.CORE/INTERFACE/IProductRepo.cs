using ECO.CORE.ENTITY;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface IProductRepo
	{
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductByAsync(Product product);
        Task UpdateProductByAsync(Product product);
        Task DeleteProductByAsync(int id);
        Task<bool> AddProductAsync(string name, string description, int stock,  IFormFile ImageData);
        Task<bool> DeleteProductAsync(int productId);
        Task<IEnumerable<object>> SearchProductsAsync(string searchTerm);
    }
}
