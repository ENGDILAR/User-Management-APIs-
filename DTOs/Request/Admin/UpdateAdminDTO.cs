using System.ComponentModel.DataAnnotations;

namespace ApostropheTask.DTOs.Request.Admin
{
    public class UpdateAdminDTO
    {
        public  string? FirstName { get; set; }
        public  string? LastName { get; set; }
        public  string? Address { get; set; }
        public  string? Phone { get; set; }
        public  string? Email { get; set; }
        public  string? Password { get; set; }
   
        public  string? PasswordConfirmation { get; set; }
    }
}
