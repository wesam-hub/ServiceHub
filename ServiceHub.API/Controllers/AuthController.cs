using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceHub.Application.DTOS.Auth;
using ServiceHub.Application.Interfaces;
using ServiceHub.Infrastructure.Identity;
using System.Security.Claims;

namespace ServiceHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly IValidator<RegisterDto> _registerValidator;

        private readonly IValidator<LoginDto> _loginValidator;

        private readonly IValidator<ChangePasswordDto> _changePasswordValidator;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            IValidator<RegisterDto> registerValidator,
            IValidator<LoginDto> loginValidator,
            IValidator<ChangePasswordDto> changePasswordValidator,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _changePasswordValidator = changePasswordValidator;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        // for test 
        [Authorize(Roles = "Manager")]
        [HttpGet("manager-test")]
        public IActionResult ManagerTest()
        {
            return Ok("Welcome Manager");
        }



        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok("You are authenticated.");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var validationResult =
                await _registerValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }


            var existingUser =
                await _userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists.");
            }


            var user = new ApplicationUser
            {
                UserName = dto.Email.Split('@')[0],
                Email = dto.Email
            };


            var result =
                await _userManager.CreateAsync(user, dto.Password);


            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var roleResult =
                await _userManager.AddToRoleAsync(user, "Employee");

            if (!roleResult.Succeeded)
            {
                return BadRequest(roleResult.Errors);
            }

            return Ok("User registered successfully.");
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var validationResult =
                await _loginValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var user =
                await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var isPasswordValid =
                await _userManager.CheckPasswordAsync(
                    user,
                    dto.Password);

            if (!isPasswordValid)
            {
                return Unauthorized("Invalid email or password.");
            }

            var roles =
                await _userManager.GetRolesAsync(user);

            var token =
                _jwtTokenGenerator.GenerateToken(
                    user.Id,
                    user.Email!,
                    user.UserName!,
                    roles);

            return Ok(new
            {
                token,
                email = user.Email,
                userName = user.UserName,
                roles
            });
        }

        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordDto dto)
        {

            var validationResult =
               await _changePasswordValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var result =
                await _userManager.ChangePasswordAsync(
                    user,
                    dto.OldPassword,
                    dto.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Password changed successfully.");
        }

    }
}
