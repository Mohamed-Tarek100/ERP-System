using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Identity.Constants
{
    public class DefaultRole
    {
        public const string Admin = nameof(Admin);
        public const string AdminRoleId = "9aa68b09-9b6f-4c1f-8cc0-47b246257be1";
        public const string AdminRoleConcurrencyStamp= "ec518bef-16fc-48fb-b3ae-2a6a826503c3";



        public const string Member = nameof(Member);
        public const string MemberRoleId = "bad0b480-7b46-4e80-9f6e-588066e409ac";
        public const string MemberRoleConcurrencyStamp = "e7acc8dd-91b8-4b83-a6b0-88a807e82782";
    }
}
