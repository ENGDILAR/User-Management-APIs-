using System.ComponentModel.DataAnnotations;

namespace ApostropheTask.DTOs.Request.Admin
{
    public class AdminRequestDTO
    {
 
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
       public required string Email { get; set; }
        public required string Password { get; set; }
     
        public required string PasswordConfirmation { get; set; }
    }
}
