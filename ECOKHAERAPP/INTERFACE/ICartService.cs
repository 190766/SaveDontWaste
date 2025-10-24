using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  ECOKHAERAPP.INTERFACE
{
	public interface ICartService
	{
		Task<bool> AddToCartAsync(int userId, int productId, int quantity);
		Task<bool> RemoveFromCartAsync(int userId, int productId);
		Task<bool> UpdateCartItemAsync(int userId, int productId, int quantity);
		Task<string?> GetCartDetailsAsync(int userId);
		Task<List<string>?> GetAllCartsAsync();
		Task<bool> ClearCartAsync(int userId);
		Task<bool> isrealcartAsync(int userId, Customer customer);
    }
}
