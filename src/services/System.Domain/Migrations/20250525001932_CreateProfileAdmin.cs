using Microsoft.EntityFrameworkCore.Migrations;
using Util.Utils;

#nullable disable

namespace System.Domain.Migrations
{

 

    /// <inheritdoc />
    public partial class CreateProfileAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Profile",
                columns: new[] {
                    "Id",
                    "Name",
                    "Description",
                    "Type",
                    "DateCreated",
                    "Active",
                    "IdUserInserted"                },
                values: new object[] {
                    1,
                    "Admin",
                    "Administrator profile with all permissions.",
                    "Admin",
                    CommonMethods.GetDateTimeNow(),
                    true,
                    1
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Profile",
                keyColumn: "Id",
                keyValue: 1
            );
        }
    }
}
