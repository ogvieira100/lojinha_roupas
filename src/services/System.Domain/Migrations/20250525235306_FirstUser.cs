using Microsoft.EntityFrameworkCore.Migrations;
using Util.Utils;

#nullable disable

namespace System.Domain.Migrations
{
    /*
  {
       "email": "osmargv100@gmail.com",
       "userName": "ogvieira",
       "password": "teste123456!",
       "confirmPassword": "teste123456!",
       "birthDate": "1981-05-25T13:33:34.708Z",
       "name": "Osmar Gonçalves Vieira"
     }
  */
    /// <inheritdoc />
    public partial class FirstUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[]
                {
                "Id",
                "Name",
                "BirthDate",
                "DateUpdated",
                "IdUserUpdated",
                "DateDeleted",
                "IdUserDeleted",
                "DateCreated",
                "IdUserInserted",
                "Active",
                "UserName",
                "NormalizedUserName",
                "Email",
                "NormalizedEmail",
                "EmailConfirmed",
                "PasswordHash",
                "SecurityStamp",
                "ConcurrencyStamp",
                "PhoneNumber",
                "PhoneNumberConfirmed",
                "TwoFactorEnabled",
                "LockoutEnd", 
                "LockoutEnabled",
                "AccessFailedCount"
                },
                values: new object[,]
                {
                {
                    1,
                    "Osmar Gonçalves Vieira",
                    CommonMethods.GetDateTimeToBrasilia(new DateTime(1981, 5, 25, 10, 33, 34)),
                    null,
                    null,
                    null,
                    null,
                    CommonMethods.GetDateTimeToBrasilia(DateTime.Parse("2025-05-25T11:28:44.53242")),
                    1,
                    true,
                    "ogvieira",
                    "OGVIEIRA",
                    "osmargv100@gmail.com",
                    "OSMARGV100@GMAIL.COM",
                    true,
                    "AQAAAAIAAYagAAAAEPO39SQNLbqHZpThMnvU2YMifhmIvgwDh6Jif3lSqPBDEY855zreG2sBC+LeR4PV0Q==",
                    "2IZ6DW6K2JVDYFWCTXI5DM3M2QMQSVNN",
                    "f66b0b20-204d-47fe-b66e-70460f7e3aab",
                    null,
                    false,
                    false,
                    null,
                    true,
                    0
                }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
