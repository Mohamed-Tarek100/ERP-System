using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Department.Query.GetDepartments
{
    public class GetDepartmentsQueryValidator:AbstractValidator<GetDepartmentsQuery>
    {
        public GetDepartmentsQueryValidator()
        {
            RuleFor(x => x.page)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Page Must Be More Than 0");


            RuleFor(x => x.pageSize)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Page Size Must Be More Than 0");
        }
    }
}
