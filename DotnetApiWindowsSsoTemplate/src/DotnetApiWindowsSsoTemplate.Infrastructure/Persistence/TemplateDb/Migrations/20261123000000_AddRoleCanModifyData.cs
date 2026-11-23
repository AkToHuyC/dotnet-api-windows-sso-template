using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb;

#nullable disable

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.Migrations;

[DbContext(typeof(TemplateDbContext))]
[Migration("20261123000000_AddRoleCanModifyData")]
public partial class AddRoleCanModifyData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(name: "CanModifyData", table: "Roles", type: "boolean", nullable: false, defaultValue: false);
        migrationBuilder.Sql("UPDATE \"Roles\" SET \"CanModifyData\" = TRUE WHERE \"IsAdmin\" = TRUE;");
        migrationBuilder.AddCheckConstraint(name: "CK_Roles_AdminCanModify", table: "Roles", sql: "NOT \"IsAdmin\" OR \"CanModifyData\"");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "CK_Roles_AdminCanModify", table: "Roles");
        migrationBuilder.DropColumn(name: "CanModifyData", table: "Roles");
    }
}
