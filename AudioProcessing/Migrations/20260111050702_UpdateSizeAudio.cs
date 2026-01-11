using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AudioProcessing.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSizeAudio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "SizeMb",
                table: "AudioMetadatasModel",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SizeMb",
                table: "AudioMetadatasModel");
        }
    }
}
