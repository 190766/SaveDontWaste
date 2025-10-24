using AutoMapper;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  ECOKHAERAPP.SERVICE
{
    public class CustommerService : ICustommerService
    {
        private readonly ICustommerRepo _custommerRepo;
        private readonly IMapper mapper;
        public CustommerService(ICustommerRepo custommerRepo)
        {
            _custommerRepo = custommerRepo;
        }
        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            return await _custommerRepo.DeleteCustomerAsync(customerId);
        }

        public async Task<List<string>?> GetAllCustomersAsync()
        {
            var customers = await _custommerRepo.GetAllCustomersAsync();
            if (customers != null)
            {
                return customers.Select(c => c.ToString()).ToList();
            }
            return null;

        }

        public async Task<string?> GetCustomerDetailsAsync(int customerId)
        {
            var customer = await _custommerRepo.GetByIdAsync(customerId);
            if (customer != null)
            {
                return customer.ToString();
            }
            return null;
        }

        public Task<bool> isrealcustomerAsync(int customerId, Userophanagehelper userophanagehelper)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegisterCustomerAsync(string name, string email, string password, string phone)
        {
            return await _custommerRepo.RegisterCustomerAsync(name, email, password, phone);
        }

        public Task<bool> RegisterCustomerAsync(string? name, string? email, string? password, object phonenum)
        {
            throw new NotImplementedException();
        }

        public async Task<List<string>?> SearchCustomersAsync(string searchTerm)
        {
            var customers = await _custommerRepo.SearchCustomersAsync(searchTerm);
            if (customers != null)
            {
                return customers.Select(c => c.ToString()).ToList();
            }
            return null;
        }

        public async Task<bool> UpdateCustomerAsync(int customerId, string name, string email, string phone)
        {
            return await _custommerRepo.UpdateCustomerAsync(customerId, name, email, phone);
        }
    }
}
