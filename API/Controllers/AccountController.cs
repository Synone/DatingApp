using API.Data;
using API.DTOs;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace API.Controllers
{
    public class AccountController(AppDbContext dbContext) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<AppUser>> Register(RegisterDto registerDto)
        {
            if (await IsEmailExist(registerDto.Email)) return BadRequest("Email already exist.");
           using var hmac = new HMACSHA512();

           var newUser = new AppUser
           {
               Email = registerDto.Email,
               DisplayName = registerDto.DisplayName,
               PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password)),
               PasswordSalt = hmac.Key // Get internal generated key for later use
           };

            dbContext.Users.Add(newUser);
            await dbContext.SaveChangesAsync();
            return newUser;
        }

        private async Task<bool> IsEmailExist(string email)
        {
            return await dbContext.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
        }
        [HttpPost("login")]
        public async Task<ActionResult<AppUser>> Login(LoginDto loginRequest)
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(x => x.Email.ToLower() == loginRequest.Email.ToLower());
            if (user == null) return Unauthorized("Invalid email address.");
            using var hmac = new HMACSHA512(user.PasswordSalt); // Passing the stored salt key, to compute hash with the same key (internally automatically generate new key if not passed)
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginRequest.Password));
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i]) return Unauthorized("Invalid password.");
            }
            return user;
        }
    }
}
