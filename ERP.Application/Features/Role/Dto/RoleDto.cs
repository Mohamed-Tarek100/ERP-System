using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Application.Features.Role.Dto
{
    public  class RoleDto
    {

        public string Id { get; set; }
        public string Name { get; set; }

        public List<string> Permissions { get; set; } = [];




    }
}
