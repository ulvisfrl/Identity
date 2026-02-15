using Identity.Dtos;
using Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto request, CancellationToken cancellationToken)
        {
            AppUser appUser = new()
            {
                Email = request.Email,
                UserName = request.UserName,
                FirstName = request.FirsName,
                LastName = request.FirsName,
            };

            var result = await userManager.CreateAsync(appUser, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto request, CancellationToken cancellationToken)
        {
            AppUser? appUser = await userManager.FindByIdAsync(request.Id.ToString());

            if (appUser is null)
            {
                return BadRequest(new { Message = "Istifadeci tapilmadi" });
            }

            var result = await userManager.ChangePasswordAsync(appUser, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(x => x.Description));
            }

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> ForgotPassword(string email, CancellationToken cancellationToken)
        {
            AppUser? appUser = await userManager.FindByEmailAsync(email);
            if (appUser is null)
            {
                return BadRequest(new { Message = "Istifadeci tapilmadi" });
            }

            string token = await userManager.GeneratePasswordResetTokenAsync(appUser);

            return Ok(new { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ForgorPassword(ChangePasswordUsingToken request, CancellationToken cancellationToken)
        {
            AppUser? appUser = await userManager.FindByEmailAsync(request.Email);

            if (appUser is null)
            {
                return BadRequest(new { Message = "Istifadeci tapilmadi" });
            }

            var result = await userManager.ResetPasswordAsync(appUser, request.Token, request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(x => x.Description));
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto request, CancellationToken cancellationToken)
        {
            AppUser? appUser = await userManager.Users.FirstOrDefaultAsync(x => x.Email == request.UserNameOrEmail || x.UserName == request.UserNameOrEmail, cancellationToken);

            if (appUser is null)
            {
                return BadRequest(new { Message = "Istifadeci tapilmadi" });
            }
            var result = await signInManager.CheckPasswordSignInAsync(appUser, request.Password, true);

            if (result.IsLockedOut)
            {
                TimeSpan? timeSpan = appUser.LockoutEnd - DateTime.UtcNow;
                if (timeSpan is not null)
                {
                    return StatusCode(500, "Blocked");
                }
                else
                {
                    return StatusCode(500, "Blocked");
                }
            }

            if (!result.Succeeded)
            {
                return StatusCode(500, "Sifre yanlis");
            }

            if (result.IsNotAllowed)
            {
                return StatusCode(500, "Mail adresiniz dogrulanmayib");
            }

            return Ok("Ugurlu giris");

        }
    }
}
