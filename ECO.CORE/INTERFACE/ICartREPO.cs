using ECO.CORE.ENTITY;

namespace  ECO.CORE.INTERFACE
{
	public interface ICartREPO
	{
        Task<IEnumerable<CartItem>> GetCartItemsAsync();
        Task AddCartAsync(CartItem cartItem);
        Task RemoveFromCartAsync(int id);
        Task<bool> AddAsync(int userId, int productId, int quantity);
        Task GetCartItemsByUserIdAsync(int userId);
    }
}
