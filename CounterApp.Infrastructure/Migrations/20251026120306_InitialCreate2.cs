using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CounterApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Counters",
                schema: "dbo",
                table: "Counters");

            migrationBuilder.RenameTable(
                name: "Counters",
                schema: "dbo",
                newName: "Counter");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Counter",
                table: "Counter",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Counter",
                table: "Counter");

            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "Counter",
                newName: "Counters",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Counters",
                schema: "dbo",
                table: "Counters",
                column: "Id");
        }
    }
}
