namespace ApostropheTask.DTOs.Response
{
    public class PersonResponseDTO
    {
        public int Id { get; set; }
        public required string FirstName { set; get; }
        public required string LastName { set; get; }
        public string? Address { set; get; }
        public int UserId { set; get; }
        public required string Email { get; set; }
    }
}
