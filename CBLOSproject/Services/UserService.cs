using CBLOSproject.DTO;
using CBLOSproject.Models;
using CBLOSproject.Services;
using CorporateBankLoan.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CBLOSproject.Services
{
    public class UserService : IUserService
    {
        private readonly BankingContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(
            BankingContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<UserProfile> RegisterUserAsync(RegisterUserDto dto)
        {
            var newUser = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(newUser, dto.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            var roleName = string.IsNullOrEmpty(dto.Role) ? "LOAN_OFFICER" : dto.Role.ToUpper();
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));

            await _userManager.AddToRoleAsync(newUser, roleName);

            var profile = new UserProfile
            {
                Username = dto.Username,
                Password = dto.Password,
                Email = dto.Email,
                Role = Enum.Parse<UserRole>(roleName),
                IdentityUserId = newUser.Id
            };

            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return profile;
        }

        public async Task<UserProfile> GetUserByIdAsync(int profileId)
        {
            return await _context.UserProfiles
                .Include(p => p.IdentityUser)
                .FirstOrDefaultAsync(p => p.UserId == profileId);
        }

        public async Task<UserProfile> GetUserByIdentityIdAsync(string identityUserId)
        {
            return await _context.UserProfiles
                .Include(p => p.IdentityUser)
                .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);
        }

        public async Task<IEnumerable<UserProfile>> GetAllUsersAsync()
        {
            return await _context.UserProfiles
                .Include(p => p.IdentityUser)
                .ToListAsync();
        }

        public async Task<bool> DeleteUserAsync(int profileId)
        {
            var profile = await _context.UserProfiles.FindAsync(profileId);
            if (profile == null) return false;

            var appUser = await _userManager.FindByIdAsync(profile.IdentityUserId);
            if (appUser != null)
            {
                await _userManager.DeleteAsync(appUser);
            }

            _context.UserProfiles.Remove(profile);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}