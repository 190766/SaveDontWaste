using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
	public interface IUserOrphanager
	{
        Task<bool> RegisterAsync(string username, string password, string email, string admin);
        Task<bool> LoginAsync(string username, string password);
        Task<bool> LogoutAsync(string username);
        Task<bool> ChangePasswordAsync(string username, string oldPassword, string newPassword);
        Task<bool> ResetPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(string username, string newPassword);
        Task<bool> ResetPasswordAsync(string username, string newPassword, string confirmPassword);
        Task<bool> DeleteUserAsync(string username);
        Task<bool> DeleteUserAsync(string username, string admin);
        Task<bool> UpdateUserAsync(string username, string email, string phoneNumber);
        Task<bool> UpdateUserAsync(string username, string email, string phoneNumber, string admin);
        Task<string?> GetUserRoleAsync(string username);
        Task<List<string>?> GetAllUserRolesAsync();
        Task<bool> AddUserOrphanageAsync(int orphanageId, string name, string email, string phoneNumber , IFormFile formFile);
    }
}
