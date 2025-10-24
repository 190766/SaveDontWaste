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
    public class CUstommerREPO : ICustommerRepo
    {
        private readonly APPDB _context;
        public CUstommerREPO(APPDB context)
        {
            _context = context;
        }

        public async Task AddAsync(Customer custommer)
        {
            await _context.Customers.AddAsync(custommer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public Task<bool> DeleteCustomerAsync(int customerId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await Task.FromResult(_context.Customers.ToList());

        }

        public Task<IEnumerable<object>> GetAllCustomersAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task GetCustomerByIdAsync(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            return;

        }

        public async Task<bool> RegisterCustomerAsync(string name, string email, string password, string phone)
        { 
            var customer = new Customer
            {
                Name = name,
                Email = email,
                Password = password,
                Phone = phone
            };
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
         }

        public async Task<IEnumerable<object>> SearchCustomersAsync(string searchTerm)
        {
            var results = _context.Customers
                .Where(c => (c.Name != null && c.Name.Contains(searchTerm)) ||
                            (c.Email != null && c.Email.Contains(searchTerm)) ||
                            (c.Phone != null && c.Phone.Contains(searchTerm)))
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Email,
                    c.Phone
                }).ToList();
            return await Task.FromResult(results);
        }

        public async Task UpdateAsync(Customer custommer)
        {
            _context.Customers.Update(custommer);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCustomerAsync(int customerId, string name, string email, string phone)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
            {
                customer.Name = name;
                customer.Email = email;
                customer.Phone = phone;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
