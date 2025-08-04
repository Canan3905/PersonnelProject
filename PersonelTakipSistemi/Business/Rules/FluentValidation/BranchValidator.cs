using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.FluentValidation
{
    public class BranchValidator : AbstractValidator<Branch>
    {
        public BranchValidator()
        {
            RuleFor(b => b.BranchName).NotEmpty();
            RuleFor(b => b.BranchName).MinimumLength(2);

            RuleFor(b => b.City).NotEmpty();
            RuleFor(b => b.City).MinimumLength(3);
            RuleFor(b => b.City).Matches("^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$");
        }
    }
}
