using AutoMapper;
 
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.SERVICE
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        private readonly IMapper mapper;
        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        public async Task<bool> AddProductAsync(string name, string description,  int stock,IFormFile formfile)
        {
            return await _productRepo.AddProductAsync(name, description,   stock , formfile);
        }

        

        public async Task<bool> DeleteProductAsync(int productId)
        {
            return await _productRepo.DeleteProductAsync(productId);
        }

        public async Task<List<string>?> GetAllProductsAsync()
        {
            var products = await _productRepo.GetAllProductsAsync();
            if (products != null)
            {
                return products.Select(p => p.ToString()).ToList();
            }
            return null;
        }

        public async Task<string?> GetProductDetailsAsync(int productId)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            if (product != null)
            {
                return product.ToString();
            }
            return null;
        }

        public async Task<bool> isrealproductAsync(int productId)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            return product != null;
        }

        public async Task<List<string>?> SearchProductsAsync(string searchTerm)
        {
            var products = await _productRepo.SearchProductsAsync(searchTerm);
            if (products != null)
            {
                return products.Select(p => p.ToString()).ToList();
            }
            return null;
        }

        public async Task<bool> UpdateProductAsync(int productId, string name, string description, int stock)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            if (product != null)
            {
                product.Name = name;
                product.Description = description;
                  await _productRepo.UpdateProductByAsync(product);
                return true;
            }
            return false;
        }
    }
}
