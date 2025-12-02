namespace ApostropheTask.DTOs.Response
{
    public class AdminResponseDTO
    {
        public int AdminId { get; set; }
        public int UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
 

    }
}
