using AutoMapper;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.SERVICE
{
    public class CategoryService : ICategeryService
    {
       private readonly ICategoryREPO categoryREPO;
        private readonly IMapper mapper;
        public CategoryService(ICategoryREPO categoryREPO, IMapper mapper)
        {
            this.categoryREPO = categoryREPO;
            this.mapper = mapper;
        }
        public async Task<bool> AddCategeryAsync(string name, string description)
        {
            return await categoryREPO.AddCategeryAsync(name, description);
        }

 
        public async Task<bool> DeleteCategeryAsync(int categeryId)
        {
            return await categoryREPO.DeleteCategeryAsync(categeryId);
        }

        public async Task<List<string>?> GetAllCategeriesAsync()
        {
            var categeries = await categoryREPO.GetAllCateogriesAsync();
            if (categeries != null)
            {
                return categeries.Select(c => c.ToString()).ToList();
            }
            return null;
        }

        public async Task<string?> GetCategeryDetailsAsync(int categeryId)
        {
            var categery = await categoryREPO.GetCategoryByIdAsync(categeryId);
            if (categery != null)
            {
                return categery.ToString();
            }
            return null;
        }

         public async Task<bool> isrealcategeryAsync(int categeryId)
        {
            return await categoryREPO.isrealcategeryAsync(categeryId);
        }

        public async Task<List<string>?> SearchCategeriesAsync(string searchTerm)
        {
            var categeries = await categoryREPO.SearchCategeriesAsync(searchTerm);
            if (categeries != null)
            {
                return categeries.Select(c => c.ToString()).ToList();
            }
            return null;
        }

        public async Task<bool> UpdateCategeryAsync(int categeryId, string name, string description)
        {
            var categery = await categoryREPO.GetCategoryByIdAsync(categeryId);
            if (categery != null)
            {
                categery.Name = name;
                categery.Description = description;
                await categoryREPO.UpdateCategoryByAsync(categery);
                return true;
            }
            return false;
        }
    }
}
