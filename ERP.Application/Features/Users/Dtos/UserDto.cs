using ERP.Domain.Features.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Users.Dtos
{
    public sealed record UserDto(string Id,string FirstName,string LastName,string Email,IEnumerable<string> Roles);
}
