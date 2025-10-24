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
    public class CateGoryREPO : ICategoryREPO
    {
        private readonly APPDB _context;
        public CateGoryREPO(APPDB context)
        {
            _context = context;
        }

        public async Task<bool> AddCategeryAsync(string name, string description)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException("name");
            }
            var category = new Category
            {
                Name = name,
                Description = description
            };
            await _context.SaveChangesAsync();
            return true;


        }

        public async Task AddCategoryByAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteCategeryAsync(int categeryId)
        {
            var category = await _context.Categories.FindAsync(categeryId);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteCategoryByAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }

        public Task GetAllCategeryAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Category>> GetAllCateogriesAsync()
        {
            return await Task.FromResult(_context.Categories.ToList());


        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);

        }

        public async Task<bool> isrealcategeryAsync(int categeryId)
        {
            var category = await _context.Categories.FindAsync(categeryId);
            return category != null;
        }

        public async Task<IEnumerable<object>> SearchCategeriesAsync(string searchTerm)
        {
            var results = _context.Categories
                .Where(c => c.Name.Contains(searchTerm) || c.Description.Contains(searchTerm))
                .Select(c => new { c.ID, c.Name, c.Description })
                .ToList();
            return await Task.FromResult(results);
        }

        public async Task UpdateCategoryByAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
    }
}
