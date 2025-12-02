using ApostropheTask.Models.Entities;

namespace ApostropheTask.DTOs.Request.Person
{
    public class PersonRequestDTO
    {
        public required string FirstName { set; get; }
        public required string LastName { set; get; }
        public string? Address { set; get; }


        public required string Password { get; set; }
        public required string PasswordConfirmation { get; set; }
        public required string Email { get; set; }
    }
}
