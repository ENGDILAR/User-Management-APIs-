using ApostropheTask.Models.Entities;

namespace ApostropheTask.DTOs.Request.Person
{
    public class UpdatePersonDTO
    {
        public  string? FirstName { set; get; }
        public string? LastName { set; get; }
        public string? Address { set; get; }


        public  string? Password { get; set; }
        public string? PasswordConfirmation { get; set; }
        public  string? Email { get; set; }
    }
}
