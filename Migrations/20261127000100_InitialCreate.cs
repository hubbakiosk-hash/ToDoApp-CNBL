using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TodoApi.Data;

#nullable disable
namespace TodoApi.Migrations;

[DbContext(typeof(TodoContext))]
[Migration("20261127000100_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TodoItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                IsComplete = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table => { table.PrimaryKey("PK_TodoItems", x => x.Id); });
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "TodoItems");
}
