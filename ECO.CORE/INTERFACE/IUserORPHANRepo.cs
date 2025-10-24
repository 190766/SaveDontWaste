using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface IUserORPHANRepo
	{
		Task<string?> GetUserRoleAsync(string username);
		Task<bool> IsUserInRoleAsync(string username, string role);
		Task<IEnumerable<string>?> GetAllUsersInRoleAsync(string role);
		Task AddUserToRoleAsync(string username, string role);
		Task RemoveUserFromRoleAsync(string username, string role);
		Task<bool> UserExistsAsync(string username);
		Task<bool> RoleExistsAsync(string role);
		Task<IEnumerable<string>?> GetAllRolesAsync();
        Task<bool> DeleteUserAsync(string username);
        Task DeleteUserOrphanageByIdAsync(int id);
        Task GetAllUserOrphanagesAsync();
    }
}
