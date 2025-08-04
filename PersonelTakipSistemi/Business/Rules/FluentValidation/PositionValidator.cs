using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.FluentValidation
{
    public class PositionValidator : AbstractValidator<Position>
    {
        public PositionValidator()
        {
            RuleFor(p => p.PositionName).NotEmpty();
            RuleFor(p => p.PositionName).MinimumLength(2);
            RuleFor(p => p.PositionName).Matches("^[a-zA-ZçÇğĞıİöÖşŞüÜ. ]+$");

        }
    }
}
