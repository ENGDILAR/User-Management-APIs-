using ApostropheTask.DTOs.Request.Admin;
using FluentValidation;

namespace ApostropheTask.Validators.Admin_Validation
{
    public class UpdateAdminValidation :AbstractValidator<UpdateAdminDTO>
    {
        public UpdateAdminValidation()
        {
            RuleFor(a => a.Email)
            .NotEmpty().WithMessage("Email Cannot be Empy")
            .EmailAddress().WithMessage("Invalid Email Address Format")
            .When(a => a.Email != null);
            

            RuleFor(a => a.FirstName)
              .NotEmpty().WithMessage("First Name Cannot be Empy")
             .MinimumLength(3).WithMessage("First Name must contain at least 3 character")
             .When(a => a.FirstName!=null);

            RuleFor(a => a.LastName)
             .NotEmpty().WithMessage("Last Name Cannot be Empy")
             .MinimumLength(3).WithMessage("Last Name must contain at least 3 character")
             .When(a => a.LastName != null);

            RuleFor(a => a.Phone)
             .NotEmpty().WithMessage("Phone Cannot be Empy")
             .Matches(@"^[0-9]+$").WithMessage("Phone must contain only digits")
             .When(a => a.Phone != null);
        


            RuleFor(a => a.Password)
                .NotEmpty().WithMessage("Password cant be Empty")
                .MinimumLength(8).WithMessage("Password must contain at least 8 characters long")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one UpperCase char")
                .Matches(@"\d").WithMessage("Password must contain at least one Number")
                .When(a=>a.Password != null);
               

            RuleFor(a => a.PasswordConfirmation)
                .Equal(a => a.Password).WithMessage("Password do not match")
                .When(a=>a.PasswordConfirmation !=null || a.Password != null);
        }
    }
}
