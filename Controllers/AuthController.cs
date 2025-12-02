using ApostropheTask.Data;
using ApostropheTask.DTOs.Request;
using ApostropheTask.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApostropheTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tService;
        public AuthController(AppDbContext context,TokenService service)
        {
            _context = context;
            _tService = service;
        }


        [HttpPost("Login", Name ="Login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginDTO creds)
        {
            var user = await _context.users.FirstOrDefaultAsync(u => u.Email == creds.Email);

            if(user == null || !BCrypt.Net.BCrypt.Verify(creds.Password,user.Password))
            {
                return Unauthorized("Invalid Email or Password");
            }
            var token = _tService.GenerateToken(user);
            return Ok(new { Token= token });
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [HttpDelete("Delete_Account",Name ="Delete Account")]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var uid = User.FindFirst("UId")?.Value;
          
            if(uid == null)
            {
                return Unauthorized("Please Login First");
            }
            int UserId = int.Parse(uid);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = await _context.users.FindAsync(UserId);

                if (user == null)
                {
                    return NotFound($"User with ID {UserId} Not Found");
                }

                if(user.role == Models.Entities.enRole.Admin)
                {
                    var admin =await _context.admins.FirstOrDefaultAsync(admin => admin.UserId == UserId);
                    if (admin != null)
                      _context.admins.Remove(admin);
                }
                else
                {
                    var person = await _context.people.FirstOrDefaultAsync(p => p.UserId == UserId);
                    if (person != null)
                        _context.people.Remove(person);
                }
                _context.users.Remove(user);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Your Account Was deleted successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, "Error while deleting Account.");
            }
        }
    }
}
