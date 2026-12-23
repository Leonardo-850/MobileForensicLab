using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFL.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCaseSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Purpose = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ResponsibleId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cases", x => x.Id);
                    table.CheckConstraint("CK_Cases_Code", "length(\"Code\") BETWEEN 1 AND 40");
                    table.CheckConstraint("CK_Cases_Purpose", "length(\"Purpose\") BETWEEN 1 AND 500");
                    table.CheckConstraint("CK_Cases_ResponsibleId", "length(\"ResponsibleId\") BETWEEN 1 AND 128");
                    table.CheckConstraint("CK_Cases_Status", "\"Status\" IN ('Draft', 'Active', 'Suspended', 'UnderReview', 'Closed')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_Code",
                table: "Cases",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cases");
        }
    }
}
