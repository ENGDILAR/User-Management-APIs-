namespace ApostropheTask.Models.Entities
{
    public class clsAdmin
    {
        public int Id { set; get; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public int UserId { get; set; }

        public  clsUser? user { get; set; }
    }
}
