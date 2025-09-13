using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordHashingDemo.Data;
using PasswordHashingDemo.DTOs;
using PasswordHashingDemo.Models;
using PasswordHashingDemo.Utilities;

namespace PasswordHashingDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserDbContext _userDbContext;

        public UserController(UserDbContext userDbContext)
        {
            _userDbContext = userDbContext;
        }

        //POST: api/user/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationDTO registrationDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            PasswordHasher.CreatePasswordHash(registrationDTO.Password, out byte[] passwordHash, out byte[] passwordSalt);

            var user = new User
            {
                FirstName = registrationDTO.FirstName,
                LastName = registrationDTO.LastName,
                Email = registrationDTO.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt
            };

            _userDbContext.Users.Add(user);
            await _userDbContext.SaveChangesAsync();

            return Ok(new { Message = "User registered successfully." });
        }

        //POST: api/user/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userDbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

            if(user == null)
                return Unauthorized("Invalid email or password.");

            // Verify the password
            if (!PasswordHasher.VerifyPasswordHash(loginDTO.Password, user.PasswordHash, user.PasswordSalt))
                return Unauthorized("Invalid email or password.");
            // TODO: Generate JWT or other token as needed
            return Ok(new { Message = "User logged in successfully." });

        }
    }
}
