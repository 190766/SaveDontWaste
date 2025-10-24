using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface ICategoryREPO
	{
        Task<IEnumerable<Category>> GetAllCateogriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task AddCategoryByAsync(Category category);
        Task UpdateCategoryByAsync(Category category);
        Task DeleteCategoryByAsync(int id);
        Task<bool> AddCategeryAsync(string name, string description);
        Task<bool> DeleteCategeryAsync(int categeryId);
        Task<bool> isrealcategeryAsync(int categeryId);
        Task<IEnumerable<object>> SearchCategeriesAsync(string searchTerm);
        Task GetAllCategeryAsync();
    }
}
