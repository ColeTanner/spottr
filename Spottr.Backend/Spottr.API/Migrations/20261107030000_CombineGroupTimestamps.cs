using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Spottr.API.Data;

#nullable disable

namespace Spottr.API.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261107030000_CombineGroupTimestamps")]
public partial class CombineGroupTimestamps : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE "Groups"
            SET "StartDate" = (("StartDate" AT TIME ZONE 'UTC')::date + ("StartTime" AT TIME ZONE 'UTC')::time) AT TIME ZONE 'UTC',
                "EndDate" = (("EndDate" AT TIME ZONE 'UTC')::date + ("EndTime" AT TIME ZONE 'UTC')::time) AT TIME ZONE 'UTC';
            """);

        migrationBuilder.RenameColumn(name: "StartDate", table: "Groups", newName: "StartTimestamp");
        migrationBuilder.RenameColumn(name: "EndDate", table: "Groups", newName: "EndTimestamp");
        migrationBuilder.DropColumn(name: "StartTime", table: "Groups");
        migrationBuilder.DropColumn(name: "EndTime", table: "Groups");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "StartTimestamp", table: "Groups", newName: "StartDate");
        migrationBuilder.RenameColumn(name: "EndTimestamp", table: "Groups", newName: "EndDate");
        migrationBuilder.AddColumn<DateTime>(name: "StartTime", table: "Groups", type: "timestamp with time zone", nullable: false, defaultValue: DateTime.UnixEpoch);
        migrationBuilder.AddColumn<DateTime>(name: "EndTime", table: "Groups", type: "timestamp with time zone", nullable: false, defaultValue: DateTime.UnixEpoch);
        migrationBuilder.Sql("""
            UPDATE "Groups" SET "StartTime" = "StartDate", "EndTime" = "EndDate";
            """);
    }
}