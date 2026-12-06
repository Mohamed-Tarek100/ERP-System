using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Project.Command.CreateProject
{
    public class CreateProjectCommandValidator:AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectCommandValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty()
               .WithMessage("Project name is required.");


            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Project description is required.");


            RuleFor(x => x.OwnerId)
                .NotEmpty()
                .WithMessage("Project owner is required.");

            RuleFor(x => x.StartDate)
                .NotEmpty()
                .WithMessage("Project start date is required.");

            RuleFor(x => x.DueDate)
                .NotEmpty()
                .WithMessage("Project due date is required.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("Due date must be after start date.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid project status.");
        }
    }
}
