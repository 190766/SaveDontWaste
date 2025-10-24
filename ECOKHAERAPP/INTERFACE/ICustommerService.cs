using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
	public interface ICustommerService
	{
		Task<bool> RegisterCustomerAsync(string name, string email, string password, string phone);
		Task<bool> UpdateCustomerAsync(int customerId, string name, string email, string phone);
		Task<bool> DeleteCustomerAsync(int customerId);
		Task<string?> GetCustomerDetailsAsync(int customerId);
		Task<List<string>?> GetAllCustomersAsync();
		Task<List<string>?> SearchCustomersAsync(string searchTerm);
		Task<bool> isrealcustomerAsync(int customerId,Userophanagehelper userophanagehelper);
        Task<bool> RegisterCustomerAsync(string? name, string? email, string? password, object phonenum);
    }
}
