using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface ICustommerRepo
	{
        Task<IEnumerable<Customer>> GetAll();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer custommer);
        Task UpdateAsync(Customer custommer);
        Task DeleteAsync(int id);
        Task SaveChangesAsync(); // Ensure changes are saved to the database
        Task<bool> DeleteCustomerAsync(int customerId);
        Task<IEnumerable<object>> GetAllCustomersAsync();
        Task GetCustomerByIdAsync(int customerId);
        Task<bool> RegisterCustomerAsync(string name, string email, string password, string phone);
        Task<IEnumerable<object>> SearchCustomersAsync(string searchTerm);
        Task<bool> UpdateCustomerAsync(int customerId, string name, string email, string phone);
    }
}
