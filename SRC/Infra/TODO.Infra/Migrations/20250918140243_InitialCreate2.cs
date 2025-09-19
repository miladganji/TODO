using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TODO.Infra.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tbl_User_Tbl_ToDo_ToDoID",
                table: "Tbl_User");

            migrationBuilder.DropIndex(
                name: "IX_Tbl_User_ToDoID",
                table: "Tbl_User");

            migrationBuilder.DropColumn(
                name: "ToDoID",
                table: "Tbl_User");

            migrationBuilder.AddColumn<long>(
                name: "UserID",
                table: "Tbl_ToDo",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_ToDo_UserID",
                table: "Tbl_ToDo",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tbl_ToDo_Tbl_User_UserID",
                table: "Tbl_ToDo",
                column: "UserID",
                principalTable: "Tbl_User",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tbl_ToDo_Tbl_User_UserID",
                table: "Tbl_ToDo");

            migrationBuilder.DropIndex(
                name: "IX_Tbl_ToDo_UserID",
                table: "Tbl_ToDo");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Tbl_ToDo");

            migrationBuilder.AddColumn<long>(
                name: "ToDoID",
                table: "Tbl_User",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_User_ToDoID",
                table: "Tbl_User",
                column: "ToDoID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tbl_User_Tbl_ToDo_ToDoID",
                table: "Tbl_User",
                column: "ToDoID",
                principalTable: "Tbl_ToDo",
                principalColumn: "ID");
        }
    }
}
