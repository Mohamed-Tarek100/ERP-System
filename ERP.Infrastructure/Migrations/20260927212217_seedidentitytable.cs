using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seedidentitytable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "9aa68b09-9b6f-4c1f-8cc0-47b246257be1", "ec518bef-16fc-48fb-b3ae-2a6a826503c3", false, false, "Admin", "ADMIN" },
                    { "bad0b480-7b46-4e80-9f6e-588066e409ac", "e7acc8dd-91b8-4b83-a6b0-88a807e82782", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "ccf56e8c-8558-4434-9c5d-2d50c3aef322", 0, "93c7284c-b1c8-4579-95dd-e30a6085ac4a", "erpadmin@gmail.com", true, "ERP System", "Admin", false, null, "ERPADMIN@GMAIL.COM", "ERPADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEGuE75x/soFvwLw7NmwM/uTxgT0KWj/uwN/sx615T6EMtca0LFPPTB0ntuGOmYCHzA==", null, false, "D80B85186A24408AA1E8D3CA316D96E9", false, "erpadmin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "Permissions", "users:read", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 2, "Permissions", "users:update", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 3, "Permissions", "users:delete", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 4, "Permissions", "users:create", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 5, "Permissions", "roles:create", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 6, "Permissions", "roles:read", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 7, "Permissions", "roles:delete", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" },
                    { 8, "Permissions", "roles:update", "9aa68b09-9b6f-4c1f-8cc0-47b246257be1" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "9aa68b09-9b6f-4c1f-8cc0-47b246257be1", "ccf56e8c-8558-4434-9c5d-2d50c3aef322" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bad0b480-7b46-4e80-9f6e-588066e409ac");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "9aa68b09-9b6f-4c1f-8cc0-47b246257be1", "ccf56e8c-8558-4434-9c5d-2d50c3aef322" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9aa68b09-9b6f-4c1f-8cc0-47b246257be1");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ccf56e8c-8558-4434-9c5d-2d50c3aef322");
        }
    }
}
