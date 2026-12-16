using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EByahe.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RefUsers_CodeDecodeRoles_CodeDecodeRole",
                table: "RefUsers");

            migrationBuilder.DropTable(
                name: "CodeDecodeRoles");

            migrationBuilder.RenameColumn(
                name: "CodeDecodeRole",
                table: "RefUsers",
                newName: "CodeDecodeUserRole");

            migrationBuilder.RenameIndex(
                name: "IX_RefUsers_CodeDecodeRole",
                table: "RefUsers",
                newName: "IX_RefUsers_CodeDecodeUserRole");

            migrationBuilder.CreateTable(
                name: "CodeDecodeUserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Decode = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, defaultValue: "System"),
                    DateTimeCreated = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeDecodeUserRoles", x => x.Id);
                    table.UniqueConstraint("AK_CodeDecodeUserRoles_Code", x => x.Code);
                });

            migrationBuilder.InsertData(
                table: "CodeDecodeUserRoles",
                columns: new[] { "Id", "Code", "CreatedBy", "DateTimeCreated", "Decode" },
                values: new object[,]
                {
                    { new Guid("97e75b32-691d-4611-a01a-000000000001"), 1, "System", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Normal" },
                    { new Guid("97e75b32-691d-4611-a01a-000000000002"), 2, "System", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Administrator" },
                    { new Guid("97e75b32-691d-4611-a01a-000000000003"), 3, "System", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Partner" }
                });

            // Existing numeric codes survive the column rename; enrich approved owners and members.
            migrationBuilder.Sql("""
                UPDATE r SET [CodeDecodeUserRole] = 3 FROM [RefUsers] r
                WHERE r.[CodeDecodeUserRole] = 1 AND (
                  EXISTS (SELECT 1 FROM [Partners] p WHERE p.[OwnerUserId] = r.[ExternalUserId] AND p.[PartnerApplicationId] IS NOT NULL)
                  OR EXISTS (SELECT 1 FROM [PartnerUsers] m WHERE m.[RefUserId] = r.[Id]));
                """);

            migrationBuilder.CreateIndex(
                name: "IX_CodeDecodeUserRoles_Decode",
                table: "CodeDecodeUserRoles",
                column: "Decode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RefUsers_CodeDecodeUserRoles_CodeDecodeUserRole",
                table: "RefUsers",
                column: "CodeDecodeUserRole",
                principalTable: "CodeDecodeUserRoles",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RefUsers_CodeDecodeUserRoles_CodeDecodeUserRole",
                table: "RefUsers");

            migrationBuilder.DropTable(
                name: "CodeDecodeUserRoles");

            // Partner is not available in the previous two-role lookup.
            migrationBuilder.Sql("UPDATE [RefUsers] SET [CodeDecodeUserRole] = 1 WHERE [CodeDecodeUserRole] = 3;");

            migrationBuilder.RenameColumn(
                name: "CodeDecodeUserRole",
                table: "RefUsers",
                newName: "CodeDecodeRole");

            migrationBuilder.RenameIndex(
                name: "IX_RefUsers_CodeDecodeUserRole",
                table: "RefUsers",
                newName: "IX_RefUsers_CodeDecodeRole");

            migrationBuilder.CreateTable(
                name: "CodeDecodeRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, defaultValue: "System", collation: "Latin1_General_100_BIN2"),
                    DateTimeCreated = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Decode = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeDecodeRoles", x => x.Id);
                    table.UniqueConstraint("AK_CodeDecodeRoles_Code", x => x.Code);
                    table.ForeignKey(
                        name: "FK_CodeDecodeRoles_RefUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "RefUsers",
                        principalColumn: "ExternalUserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CodeDecodeRoles",
                columns: new[] { "Id", "Code", "CreatedBy", "DateTimeCreated", "Decode" },
                values: new object[,]
                {
                    { new Guid("b4c11a63-acb7-4d86-8b09-000000000001"), 1, "System", new DateTimeOffset(new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Normal" },
                    { new Guid("b4c11a63-acb7-4d86-8b09-000000000002"), 2, "System", new DateTimeOffset(new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Administrator" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CodeDecodeRoles_CreatedBy",
                table: "CodeDecodeRoles",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CodeDecodeRoles_Decode",
                table: "CodeDecodeRoles",
                column: "Decode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RefUsers_CodeDecodeRoles_CodeDecodeRole",
                table: "RefUsers",
                column: "CodeDecodeRole",
                principalTable: "CodeDecodeRoles",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
