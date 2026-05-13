using FluentValidation;
using StudentManager.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Application.Validators
{
    public class CreateStudentValidator : AbstractValidator<CreateStudentDto>
    {
        public CreateStudentValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .GreaterThan(100)
                .LessThan(105);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Age)
                .GreaterThan(5)
                .LessThan(100);

            RuleFor(x => x.ClassName)
                .NotEmpty();
        }
    }
}
