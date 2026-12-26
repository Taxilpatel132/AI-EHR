using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AudioTranscription.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AudioFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Format = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    DurationSeconds = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ConsentGiven = table.Column<bool>(type: "bit", nullable: false),
                    ConsentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudioFiles", x => x.Id);
                    table.CheckConstraint("CK_AudioFiles_Consent", "[ConsentGiven] = 0 OR [ConsentAt] IS NOT NULL");
                    table.CheckConstraint("CK_AudioFiles_DurationSeconds", "[DurationSeconds] >= 0");
                    table.CheckConstraint("CK_AudioFiles_FileSizeBytes", "[FileSizeBytes] >= 0");
                });

            migrationBuilder.InsertData(
                table: "AudioFiles",
                columns: new[] { "Id", "ConsentAt", "ConsentGiven", "CreatedAt", "DurationSeconds", "EncounterId", "FileName", "FileSizeBytes", "Format", "StorageKey" },
                values: new object[] { new Guid("7b80c3f2-0cc9-4e77-9bf5-5fbb7e15d6a1"), null, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.00m, new Guid("11111111-1111-1111-1111-111111111111"), "sample-audio.wav", 1024L, "WAV", "seed/demo-only/sample-audio.wav" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudioFiles");
        }
    }
}
