using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AudioProcessing.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAudioModelWithUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                table: "AudioMetadatasModel",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileUrl",
                table: "AudioMetadatasModel");
        }
    }
}
