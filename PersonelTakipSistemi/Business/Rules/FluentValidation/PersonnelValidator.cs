using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.FluentValidation
{
    public class PersonnelValidator : AbstractValidator<Personnel>
    {
        public PersonnelValidator()
        {
            RuleFor(p=>p.PersonnelName).NotEmpty();
            RuleFor(p => p.PersonnelName).MinimumLength(2);
            RuleFor(p => p.PersonnelName).Matches("^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$");

            RuleFor(p=>p.DepartmentId).NotEmpty();
            
            RuleFor(p=>p.PositionId).NotEmpty();

            RuleFor(p=>p.PersonnelSurname).NotEmpty();
            RuleFor(p => p.PersonnelSurname).MinimumLength(2);
            RuleFor(p => p.PersonnelSurname).Matches("^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$");

            RuleFor(p => p.IdentityNumber).Length(11);
            RuleFor(p => p.IdentityNumber).NotEmpty();

            RuleFor(p => p.Address).MaximumLength(250);
            RuleFor(p => p.Address).NotEmpty();

            RuleFor(p => p.Education).NotEmpty();
            RuleFor(p => p.Education).Matches("^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$");

            RuleFor(p => p.BirthDate).NotEmpty();
            RuleFor(p => p.BirthDate).LessThan(DateTime.Now);

            RuleFor(p => p.PhoneNumber).NotEmpty();
            RuleFor(p => p.PhoneNumber).Length(15);

            RuleFor(p => p.HireDate).NotEmpty();
            RuleFor(p => p.HireDate).LessThan(DateTime.Now);

            



        }
    }
}
