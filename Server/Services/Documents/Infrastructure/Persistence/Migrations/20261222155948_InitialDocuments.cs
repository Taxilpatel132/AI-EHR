using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AI.EHR.Documents.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "docs");

            migrationBuilder.CreateTable(
                name: "Documents",
                schema: "docs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    RequestedType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DetectedType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RequestedPatientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RequestedAppointmentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IntakeSessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UploadedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.CheckConstraint("CK_Documents_FileSize", "[FileSizeBytes] > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Documents_CreatedAtUtc",
                schema: "docs",
                table: "Documents",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_RequestedPatientId",
                schema: "docs",
                table: "Documents",
                column: "RequestedPatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Status",
                schema: "docs",
                table: "Documents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_StorageKey",
                schema: "docs",
                table: "Documents",
                column: "StorageKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documents",
                schema: "docs");
        }
    }
}
