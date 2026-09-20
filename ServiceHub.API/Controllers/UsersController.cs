using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceHub.Application.Interfaces;
using ServiceHub.Infrastructure.Identity;

namespace ServiceHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserService _userservice;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUserService userservice)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userservice = userservice;
        }


        //assign role to user in addition on its original role 
        [HttpPost("{userId}/roles/{roleName}")]
        public async Task<IActionResult> AddRole(
            string userId,
            string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var roleExists =
                await _roleManager.RoleExistsAsync(roleName);

            if (!roleExists)
            {
                return BadRequest("Role does not exist.");
            }

            var alreadyInRole =
                await _userManager.IsInRoleAsync(user, roleName);

            if (alreadyInRole)
            {
                return BadRequest(
                    "User already has this role.");
            }

            var result =
                await _userManager.AddToRoleAsync(
                    user,
                    roleName);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(
                $"Role '{roleName}' added successfully.");
        }



        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userservice.GetAllUsersAsync();

            return Ok(users);
        }



        // replace old role with new role
        [HttpPut("{userId}/role/{newRoleName}")]
        public async Task<IActionResult> UpdateRole(
            string userId,
            string newRoleName)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var roleExists =
                await _roleManager.RoleExistsAsync(newRoleName);

            if (!roleExists)
            {
                return BadRequest("Role does not exist.");
            }

            var currentRoles =
                await _userManager.GetRolesAsync(user);

            if (currentRoles.Contains(
                newRoleName,
                StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(
                    $"User already has role '{newRoleName}'.");
            }

            if (currentRoles.Any())
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(
                        user,
                        currentRoles);

                if (!removeResult.Succeeded)
                {
                    return BadRequest(removeResult.Errors);
                }
            }

            var addResult =
                await _userManager.AddToRoleAsync(
                    user,
                    newRoleName);

            if (!addResult.Succeeded)
            {
                return BadRequest(addResult.Errors);
            }

            return Ok(
                $"User role changed to '{newRoleName}' successfully.");
        }


        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(
            string userId,
            string newEmail)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var emailResult =
                await _userManager.SetEmailAsync(
                    user,
                    newEmail);

            if (!emailResult.Succeeded)
            {
                return BadRequest(emailResult.Errors);
            }

            var newUserName = newEmail.Split('@')[0];

            var userNameResult =
                await _userManager.SetUserNameAsync(
                    user,
                    newUserName);

            if (!userNameResult.Succeeded)
            {
                return BadRequest(userNameResult.Errors);
            }

            return Ok("User updated successfully.");
        }

        [HttpPut("{userId}/reset-password")]
        public async Task<IActionResult> ResetPassword(
            string userId,
            string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            var result =
                await _userManager.ResetPasswordAsync(
                    user,
                    token,
                    newPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Password reset successfully.");
        }

    }
}
