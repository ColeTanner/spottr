using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Spottr.API.Data;

#nullable disable

namespace Spottr.API.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261107031000_RemoveGroupLengths")]
public partial class RemoveGroupLengths : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "SprintLengthDays", table: "Groups");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(name: "SprintLengthDays", table: "Groups", type: "integer", nullable: false, defaultValue: 0);
    }
}