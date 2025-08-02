using Microsoft.EntityFrameworkCore.Migrations;
using Util.Utils;

#nullable disable

namespace System.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleAdminFirstUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProfilexUsers",
                columns: new[] { 
                    "Id",
                    "ProfileId",
                    "UserId",
                    "DateCreated",
                    "IdUserInserted",
                    "Active"
                },
                values: new object[] { 
                    1,
                    1, 
                    1,
                    CommonMethods.GetDateTimeNow(),
                    1,
                    true
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);   
        }
    }
}
