using ApostropheTask.Data;
using ApostropheTask.DTOs.Request.Person;
using ApostropheTask.DTOs.Response;
using ApostropheTask.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApostropheTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("Register", Name = "Person/Register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register(PersonRequestDTO person)
        {
            if (person == null)
            {
                return BadRequest("Invalid Data please try again");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (await _context.users.AnyAsync(u => u.Email == person.Email))
                {
                    return Conflict("Email  already exists  please try again");
                }

                
                var newuser = new clsUser
                {
                    Email = person.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(person.Password),
                    role = enRole.User
                };

                await _context.users.AddAsync(newuser);
                await _context.SaveChangesAsync();

                var newperson = new clsPerson
                {
                    Address = person.Address,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    UserId = newuser.Id
                };

                await _context.people.AddAsync(newperson);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Person  registred successfully",
                    Person = new PersonResponseDTO
                    {
                        Address = newperson.Address,
                        Email = newuser.Email,
                        FirstName = newperson.FirstName,
                        LastName = newperson.LastName,
                        UserId = newuser.Id,
                        Id = newperson.Id
                    }
                });

            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected error: {ex.Message}");
            }
        }


        [HttpPatch("UpdatePerson{PersonId}", Name = "UpdatePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PersonResponseDTO>> UpdatePerson(int PersonId, UpdatePersonDTO person)
        {
            if (PersonId <= 0)
                return BadRequest($"The ID: {PersonId} is not valid.");

            var per = await _context.people
                .Include(a => a.user)
                .FirstOrDefaultAsync(a => a.Id == PersonId);

            if (per == null)
                return NotFound($"No Person found with ID {PersonId}");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (!string.IsNullOrWhiteSpace(person.Email) && per.user != null && per.user.Email != person.Email)
                {
                    bool emailExists = await _context.users.AnyAsync(u => u.Email == person.Email && u.Id != per.user.Id);
                    if (emailExists)
                        return Conflict("Email Person already exists for another user.");

                    per.user.Email = person.Email;
                }

                if (!string.IsNullOrWhiteSpace(person.FirstName))
                    per.FirstName = person.FirstName;

                if (!string.IsNullOrWhiteSpace(person.LastName))
                    per.LastName = person.LastName;

                if (!string.IsNullOrWhiteSpace(person.Address))
                    per.Address = person.Address;

               

                if (!string.IsNullOrWhiteSpace(person.Password) && per.user != null)
                    per.user.Password = BCrypt.Net.BCrypt.HashPassword(person.Password);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "person updated successfully",
                    Person = new PersonResponseDTO
                    {
                        Id = per.Id,
                        UserId = per.UserId,
                        Email = per.user.Email,
                        FirstName = per.FirstName,
                        LastName = per.LastName,
                        Address = per.Address,
                    

                    }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, $"Update failed: {ex.Message}");
            }
        }


        [HttpDelete("DeletePerson{PersonId}", Name = "DeletePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeletePerson(int PersonId)
        {
            if (PersonId <= 0)
                return BadRequest($"The ID: {PersonId} is not valid.");

            var person = await _context.people
                .Include(a => a.user)
                .FirstOrDefaultAsync(a => a.Id == PersonId);

            if (person == null)
                return NotFound($"There is no Person with ID {PersonId}");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (person.user != null)
                    _context.users.Remove(person.user);

                _context.people.Remove(person);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Person and related User deleted successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, "Error while deleting Person.");
            }
        }

        [HttpGet("GetPersonByID{PersonId}", Name = "GetPersonByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonResponseDTO>> GetPersonByID(int PersonId)
        {
            if (PersonId <= 0)
                return BadRequest($"The ID: {PersonId} is not valid.");

            var per = await _context.people
                .Include(a => a.user)
                .FirstOrDefaultAsync(d => d.Id == PersonId);
            if (per == null)
            {
                return NotFound($"There is no person with ID {PersonId}");
            }


            return Ok(new PersonResponseDTO
            {
                Address = per.Address,
                Email = per.user.Email,
                FirstName = per.FirstName,
                LastName = per.LastName,
                Id = per.Id,
                UserId = per.UserId
            });
        }


        [HttpGet("AllPeople", Name = "AllPeople")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PersonResponseDTO>>> AllPeople()
        {
            var people = await _context.people
                .Include(s => s.user)
                .ToListAsync();

            if (people.Count == 0)
                return NotFound("There are   no People in the system.");

            return Ok(
                people.Select(a => new PersonResponseDTO
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    Email = a.user.Email,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Address = a.Address,
                })
                );
        }
    }
}
