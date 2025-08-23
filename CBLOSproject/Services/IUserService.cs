using CBLOSproject.DTO;
using CBLOSproject.Models;
using CorporateBankLoan.Models;
namespace CBLOSproject.Services
{
    public interface IUserService
    {
        Task<UserProfile> RegisterUserAsync(RegisterUserDto dto);
        Task<UserProfile> GetUserByIdAsync(int profileId);
        Task<UserProfile> GetUserByIdentityIdAsync(string identityId);
        Task<IEnumerable<UserProfile>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(int profileId);
    }
}
