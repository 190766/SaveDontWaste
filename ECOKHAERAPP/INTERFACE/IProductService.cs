using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
	public interface IProductService
	{
		Task<bool> AddProductAsync(string name, string description,   int stock,IFormFile formFile);
		Task<bool> UpdateProductAsync(int productId, string name, string description,   int stock);
		Task<bool> DeleteProductAsync(int productId);
		Task<string?> GetProductDetailsAsync(int productId);
		Task<List<string>?> GetAllProductsAsync();
		Task<List<string>?> SearchProductsAsync(string searchTerm);
		Task<bool> isrealproductAsync(int productId);
    }
}
