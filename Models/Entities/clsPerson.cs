namespace ApostropheTask.Models.Entities
{
    public class clsPerson
    {
        public int Id { set; get; }
        public required string  FirstName { set; get; }
        public required string LastName { set; get; }
        public string? Address { set; get; }


        public int UserId { set; get; }

        public  clsUser? user { get; set; }

    }
}
