using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CounterApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCounterTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "Counters",
                newName: "Counters",
                newSchema: "dbo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Counters",
                schema: "dbo",
                newName: "Counters");
        }
    }
}
