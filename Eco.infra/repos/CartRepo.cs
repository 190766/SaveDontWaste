using ceo.infra.DB;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ceo.infra.repos
{
    public class CartRepo : ICartREPO
    {
        private readonly APPDB _context;
        public CartRepo(APPDB context)
        {
            _context = context;
        }

        public async Task<bool> AddAsync(int userId, int productId, int quantity)
        {
            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            };
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task AddCartAsync(CartItem cartItem)
        {
            // Validate the cart item
            if (cartItem == null)
            {
                throw new ArgumentNullException(nameof(cartItem), "Cart item cannot be null.");
            }

            // Add the cart item to the database
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsAsync()
        {
            return await Task.FromResult(_context.CartItems.ToList());


        }

        public async Task GetCartItemsByUserIdAsync(int userId)
        {
            var items = _context.CartItems.Where(c => c.UserId == userId).ToList();
            await Task.CompletedTask;
        }

        public async Task RemoveFromCartAsync(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        Task<IEnumerable<CartItem>> ICartREPO.GetCartItemsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
