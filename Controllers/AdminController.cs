using ApostropheTask.Data;
using ApostropheTask.DTOs.Request.Admin;
using ApostropheTask.DTOs.Response;
using ApostropheTask.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApostropheTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("Register",Name = "Admin/Register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register(AdminRequestDTO admin)
        {
            if(admin == null)
            {
                return BadRequest("Invalid Data please try again");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if(await _context.users.AnyAsync(u=>u.Email == admin.Email))
                {
                    return Conflict("Email already exists  please try again");
                }
             

                var newuser = new clsUser
                {
                    Email = admin.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(admin.Password),
                     role =enRole.Admin
                };

                await _context.users.AddAsync(newuser);
                await _context.SaveChangesAsync();

                var newadmin = new clsAdmin
                {
                    Address = admin.Address,
                    FirstName = admin.FirstName,
                    LastName = admin.LastName,
                    Phone = admin.Phone,
                    UserId = newuser.Id
                };

                await _context.admins.AddAsync(newadmin);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Admin registred successfully",
                    admin = new AdminResponseDTO
                    {
                     Address =newadmin.Address,
                     Email = newuser.Email,
                     FirstName = newadmin.FirstName,
                     LastName =newadmin.LastName,
                     Phone =newadmin.Phone,
                     UserId = newuser.Id,
                      AdminId = newadmin.Id
                    }
                });

            }

            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected error: {ex.Message}");
            }
        }


        [HttpPatch("UpdateAdmin{adminID}", Name = "UpdateAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AdminResponseDTO>> UpdateAdmin(int adminID,UpdateAdminDTO admin)
        {
            if (adminID <= 0)
                return BadRequest($"The ID: {adminID} is not valid.");

            var adm = await _context.admins
                .Include(a => a.user)
                .FirstOrDefaultAsync(a => a.Id == adminID);

            if (adm == null)
                return NotFound($"No admin found with ID {adminID}");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (!string.IsNullOrWhiteSpace(admin.Email) && adm.user != null && adm.user.Email != admin.Email)
                {
                    bool emailExists = await _context.users.AnyAsync(u => u.Email == admin.Email && u.Id != adm.user.Id);
                    if (emailExists)
                        return Conflict("Email already exists for another user.");

                    adm.user.Email = admin.Email;
                }

                if (!string.IsNullOrWhiteSpace(admin.FirstName))
                    adm.FirstName = admin.FirstName;

                if (!string.IsNullOrWhiteSpace(admin.LastName))
                    adm.LastName = admin.LastName;

                if (!string.IsNullOrWhiteSpace(admin.Address))
                    adm.Address = admin.Address;

                if (!string.IsNullOrWhiteSpace(admin.Phone))
                    adm.Phone = admin.Phone;
         
                if (!string.IsNullOrWhiteSpace(admin.Password) && adm.user != null)
                    adm.user.Password = BCrypt.Net.BCrypt.HashPassword(admin.Password);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Admin updated successfully",
                    admin = new AdminResponseDTO
                    {
                        AdminId = adm.Id,
                        UserId = adm.UserId,
                        Email = adm.user.Email,
                        FirstName = adm.FirstName,
                        LastName = adm.LastName,
                        Address = adm.Address,
                        Phone = adm.Phone,
                    
                    }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, $"Update failed: {ex.Message}");
            }
        }


        [HttpDelete("DeleteAdmin{AdminId}", Name = "DeleteAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAdmin(int AdminId)
        {
            if (AdminId <= 0)
                return BadRequest($"The ID: {AdminId} is not valid.");

            var admin = await _context.admins
                .Include(a => a.user)
                .FirstOrDefaultAsync(a => a.Id == AdminId);

            if (admin == null)
                return NotFound($"There is no admin with ID {AdminId}");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (admin.user != null)
                _context.users.Remove(admin.user);

                _context.admins.Remove(admin);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Admin and related User deleted successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, "Error while deleting admin.");
            }
        }

        [HttpGet("GetAdminByID{AdminId}", Name = "GetAdminByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AdminResponseDTO>> GetAdminByID(int AdminId)
        {
            if (AdminId <= 0)
                return BadRequest($"The ID: {AdminId} is not valid.");

            var adm = await _context.admins
                .Include(a => a.user)
                .FirstOrDefaultAsync(d => d.Id == AdminId);
            if (adm == null)
            {
                return NotFound($"There is no admin with ID {AdminId}");
            }


            return Ok(new AdminResponseDTO
            {
                Address = adm.Address,
                Email = adm.user.Email,
                Phone = adm.Phone,
                FirstName = adm.FirstName,
                LastName = adm.LastName,
                AdminId = adm.Id,
                UserId = adm.UserId
            });
        }


        [HttpGet("AllAdmins", Name = "AllAdmins")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AdminResponseDTO>>> AllAdmins()
        {
            var admins = await _context.admins
                .Include(s => s.user)
                .ToListAsync();

            if (admins.Count == 0)
                return NotFound("There are  no admins in the system.");

            return Ok(
                admins.Select(a => new AdminResponseDTO
                {
                    AdminId = a.Id,
                    UserId = a.UserId,
                    Email = a.user.Email,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Address = a.Address,
                    Phone = a.Phone,
                 
                })
                );
        }

    }
}
