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
    public class UserOrphanager : IUserORPHANRepo
    {
        private readonly APPDB aPPDB;
        public UserOrphanager(APPDB aPPDB)
        {
            this.aPPDB = aPPDB;
        }

        public async Task AddUserToRoleAsync(string username, string role)
        {
            // Fix: Use the correct DbSet property for users (Userorphanager) instead of the object property (Users)
            var user = await aPPDB.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            user.Role = role;
            await aPPDB.SaveChangesAsync();
        }

        public async Task<bool> DeleteUserAsync(string username)
        {
            //var us = await aPPDB.RemoveUserAsync(username);
            //if (us != null)
            //{
            //    await aPPDB.SaveChangesAsync();
            //    return true;

            //}
            throw new EntryPointNotFoundException();
         }

        public Task DeleteUserOrphanageByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<string>?> GetAllRolesAsync()
        {
            return await aPPDB.Userorphanager.Select(u => u.Role).Distinct().ToListAsync();

        }

        public Task GetAllUserOrphanagesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<string>?> GetAllUsersInRoleAsync(string role)
        {
            return await aPPDB.Userorphanager
                .Where(u => u.Role == role)
                .Select(u => u.Username)
                .ToListAsync();

        }

        public async Task<string?> GetUserRoleAsync(string username)
        {
            var user = await aPPDB.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            return user?.Role;
        }

        public async Task<bool> IsUserInRoleAsync(string username, string role)
        {
            var user = await aPPDB.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            return user != null && user.Role == role;
        }

        public async Task RemoveUserFromRoleAsync(string username, string role)
        {
            var user = await aPPDB.Userorphanager.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (user.Role != role)
            {
                throw new Exception("User is not in the specified role");
            }
            user.Role = null; // Or set to a default role if applicable
            await aPPDB.SaveChangesAsync();
        }

        public  async Task<bool> RoleExistsAsync(string role)
        {
            return await aPPDB.Userorphanager.AnyAsync(u => u.Role == role);
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await aPPDB.Userorphanager.AnyAsync(u => u.Username == username);
        }
    }
}
