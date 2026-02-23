using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMCM.Web.Identity
{
    public interface  IAccountManager
    {
        Task<bool> CheckPasswordAsync(PMCMIdentityUser user, string password);
        Task<Tuple<bool, string[]>> CreateRoleAsync(PMCMIdentityRole role, IEnumerable<string> claims);
        Task<Tuple<bool, string[]>> CreateUserAsync(PMCMIdentityUser user, IEnumerable<string> roles, string password);
        Task<Tuple<bool, string[]>> DeleteRoleAsync(PMCMIdentityRole role);
        Task<Tuple<bool, string[]>> DeleteRoleAsync(string roleName);
        Task<Tuple<bool, string[]>> DeleteUserAsync(PMCMIdentityUser user);
        Task<Tuple<bool, string[]>> DeleteUserAsync(string userId);
        Task<PMCMIdentityRole> GetRoleByIdAsync(string roleId);
        Task<PMCMIdentityRole> GetRoleByNameAsync(string roleName);
        Task<PMCMIdentityRole> GetRoleLoadRelatedAsync(string roleName);
        Task<List<PMCMIdentityRole>> GetRolesLoadRelatedAsync(int page, int pageSize);
        Task<Tuple<PMCMIdentityUser, string[]>> GetUserAndRolesAsync(string userId);
        Task<PMCMIdentityUser> GetUserByEmailAsync(string email);
        Task<PMCMIdentityUser> GetUserByIdAsync(string userId);
        Task<PMCMIdentityUser> GetUserByUserNameAsync(string userName);
        Task<IList<string>> GetUserRolesAsync(PMCMIdentityUser user);
        Task<List<Tuple<PMCMIdentityUser, string[], int>>> GetUsersAndRolesAsync(int page, int pageSize);
        Task<Tuple<bool, string[]>> ResetPasswordAsync(PMCMIdentityUser user, string newPassword);
        Task<bool> TestCanDeleteRoleAsync(string roleId);
        Task<Tuple<bool, string[]>> UpdatePasswordAsync(PMCMIdentityUser user, string currentPassword, string newPassword);
        Task<Tuple<bool, string[]>> UpdateRoleAsync(PMCMIdentityRole role, IEnumerable<string> claims);
        Task<Tuple<bool, string[]>> UpdateUserAsync(PMCMIdentityUser user);
        Task<Tuple<bool, string[]>> UpdateUserAsync(PMCMIdentityUser user, IEnumerable<string> roles);
    }
}
