using ceo.infra.DB;
 using ECO.CORE.INTERFACE;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ceo.infra.repos
{
    public class USERECOmercerREPO : IUserEComercerrepo
    {
        private readonly APPDB _context;
        public USERECOmercerREPO(APPDB context)
        {
            _context = context;
        }

        public async Task AddUserToRoleAsync(string username, string role)
        {
            // Implementation to add user to role in the database
            // Example:
            var user = await _context.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
            {
                user.Role = role;
                await _context.SaveChangesAsync();
            }
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<string>?> GetAllRolesAsync()
        {
            return await _context.Userorphanager.Select(u => u.Role).Distinct().ToListAsync();
        }

        public async Task<IEnumerable<string>?> GetAllUsersInRoleAsync(string role)
        {
            return await _context.Userorphanager
                .Where(u => u.Role == role)
                .Select(u => u.Username)
                .ToListAsync();
        }

        public async Task<string?> GetUserRoleAsync(string username)
        {
            var user = await _context.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            return user?.Role;
        }

        public async Task<bool> IsUserInRoleAsync(string username, string role)
        {
            var user = await _context.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            return user != null && user.Role == role;
        }


        public async Task RemoveUserFromRoleAsync(string username, string role)
        {
            var user = await _context.Userorphanager.FirstOrDefaultAsync(u => u.Username == username && u.Role == role);
            if (user != null)
            {
                user.Role = null; // Or set to a default role
                await _context.SaveChangesAsync();
            }
            throw new NotImplementedException();
        }

        public async Task<bool> RoleExistsAsync(string role)
        {
            return await _context.Userorphanager.AnyAsync(u => u.Role == role);
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await _context.Userorphanager.AnyAsync(u => u.Username == username);
        }
    }
}
