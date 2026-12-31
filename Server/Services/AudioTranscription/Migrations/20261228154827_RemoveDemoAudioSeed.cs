using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AudioTranscription.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDemoAudioSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AudioFiles",
                keyColumn: "Id",
                keyValue: new Guid("7b80c3f2-0cc9-4e77-9bf5-5fbb7e15d6a1"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AudioFiles",
                columns: new[] { "Id", "ConsentAt", "ConsentGiven", "CreatedAt", "DurationSeconds", "EncounterId", "FileName", "FileSizeBytes", "Format", "StorageKey" },
                values: new object[] { new Guid("7b80c3f2-0cc9-4e77-9bf5-5fbb7e15d6a1"), null, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.00m, new Guid("11111111-1111-1111-1111-111111111111"), "sample-audio.wav", 1024L, "WAV", "seed/demo-only/sample-audio.wav" });
        }
    }
}
