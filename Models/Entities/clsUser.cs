namespace ApostropheTask.Models.Entities
{
    public enum enRole {Admin=1,User=2 }
    public class clsUser
    {
      public  int Id { get; set; }
      public required string Email { get; set; }  
      public required string Password { get; set; }

      public enRole role { get; set; }
      

        public clsAdmin? admin { get; set; }
        public clsPerson? person { get; set; }

    }

}
