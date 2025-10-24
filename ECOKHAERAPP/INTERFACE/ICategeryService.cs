using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
	public interface ICategeryService
	{
		Task<bool> AddCategeryAsync(string name, string description);
		Task<bool> UpdateCategeryAsync(int categeryId, string name, string description);
		Task<bool> DeleteCategeryAsync(int categeryId);
		Task<string?> GetCategeryDetailsAsync(int categeryId);
		Task<List<string>?> GetAllCategeriesAsync();
		Task<List<string>?> SearchCategeriesAsync(string searchTerm);
		Task<bool> isrealcategeryAsync(int categeryId);
     }
}
