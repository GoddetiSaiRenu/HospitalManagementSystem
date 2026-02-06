using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagement.Migrations
{
    /// <inheritdoc />
    public partial class Initia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "roomID",
                table: "Rooms",
                newName: "RoomID");

            migrationBuilder.RenameColumn(
                name: "roomID",
                table: "Patients",
                newName: "RoomID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RoomID",
                table: "Rooms",
                newName: "roomID");

            migrationBuilder.RenameColumn(
                name: "RoomID",
                table: "Patients",
                newName: "roomID");
        }
    }
}
