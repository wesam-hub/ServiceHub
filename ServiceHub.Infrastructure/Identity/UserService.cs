using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Application.DTOS.Users;
using ServiceHub.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Infrastructure.Identity
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> IsInRoleAsync(string userId,string roleName)
        {
            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            return await _userManager.IsInRoleAsync(user,roleName);
        }

        public async Task<string?> GetUserNameByIdAsync(string userId)
        {
            var user =
                await _userManager.FindByIdAsync(userId);

            return user?.UserName;
        }

        public async Task<IEnumerable<UserSummaryDto>> GetUsersInRoleAsync(string roleName)
        {
            var users =   await _userManager.GetUsersInRoleAsync(roleName);


            return users.Select(user =>
               new UserSummaryDto
               {
                   Id = user.Id,
                   UserName = user.UserName ?? "",
                   Email = user.Email ?? "",
                   RoleName = roleName
               });

        }


        public async Task<IEnumerable<UserSummaryDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .ToListAsync();

            var result = new List<UserSummaryDto>();

            foreach (var user in users)
            {
                var roles =
                    await _userManager.GetRolesAsync(user);

                result.Add(new UserSummaryDto
                {
                    Id = user.Id,
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? "",
                    Roles = roles
                });
            }

            return result;
        }
    }
}
