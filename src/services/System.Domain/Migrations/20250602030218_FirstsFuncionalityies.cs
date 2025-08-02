using Microsoft.EntityFrameworkCore.Migrations;
using System.Domain.Models;
using Util.Utils;

#nullable disable

namespace System.Domain.Migrations
{
    /// <inheritdoc />
    public partial class FirstsFuncionalityies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Functionality",
                columns: new[] { "Id", "Name", "Description", "Active", "IdUserInserted", "DateCreated", "FunctionalityType" },
                values: new object[,]
                {
                    /*User*/
                    { 1, "Create User", "Allows the creation of new users in the system.", true, 1 , CommonMethods.GetDateTimeNow(),FunctionalityType.InsertUsers.ToString()  },
                    { 2, "Edit User", "Allows editing existing user details.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.UpdateUsers.ToString()  },
                    { 3, "Delete User", "Allows deletion of users from the system.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.DeleteUsers.ToString()  },
                    { 4, "View User", "Allows viewing user details.", true,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.ListUsers.ToString()  },
                    /*Profiles*/
                    { 5, "Create Profile", "Allows the creation of new profiles in the system.", true, 1 , CommonMethods.GetDateTimeNow(),FunctionalityType.InsertProfiles.ToString()  },
                    { 6, "Edit Profile", "Allows editing existing profiles details.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.UpdateProfiles.ToString()  },
                    { 7, "Delete Profile", "Allows deletion of profiles from the system.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.DeleteProfiles.ToString()  },
                    { 8, "View Profile", "Allows viewing profiles details.", true,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.ListProfiles.ToString()  },
                    /*ProfilexUsers*/
                    { 9, "Link ProfilexUsers", "Allows the creation of new profilexuser in the system.", true, 1 , CommonMethods.GetDateTimeNow(),FunctionalityType.LinkProfilexUsers.ToString()  },
                    { 10, "Unlink ProfilexUsers", "Allows editing existing profilexuser details.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.UnlinkProfilexUsers.ToString()  },
                    { 11, "List ProfilexUsers", "Allows deletion of profilexuser from the system.", true ,1 , CommonMethods.GetDateTimeNow(),FunctionalityType.ListProfilexUsers.ToString()  },
                    
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Functionality",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }
            );
        }
    }
}
