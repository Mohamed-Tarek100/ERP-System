using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Query.GetRoleById
{
    public class GetRoleByIdQueryValidator:AbstractValidator<GetRoleByIdQuery>
    {
        public GetRoleByIdQueryValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty()
                .WithMessage("can not be null");
        }
    }
}
