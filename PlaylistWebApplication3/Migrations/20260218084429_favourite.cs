using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlaylistWebApplication3.Migrations
{
    /// <inheritdoc />
    public partial class favourite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Favorites_AddSong_SongId",
                table: "Favorites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Favorites",
                table: "Favorites");

            migrationBuilder.DropIndex(
                name: "IX_Favorites_SongId",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "SongId",
                table: "Favorites");

            migrationBuilder.RenameTable(
                name: "Favorites",
                newName: "FavoriteSongs");

            migrationBuilder.AddColumn<string>(
                name: "AddedBy",
                table: "FavoriteSongs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ArtistName",
                table: "FavoriteSongs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SongName",
                table: "FavoriteSongs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FavoriteSongs",
                table: "FavoriteSongs",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_FavoriteSongs",
                table: "FavoriteSongs");

            migrationBuilder.DropColumn(
                name: "AddedBy",
                table: "FavoriteSongs");

            migrationBuilder.DropColumn(
                name: "ArtistName",
                table: "FavoriteSongs");

            migrationBuilder.DropColumn(
                name: "SongName",
                table: "FavoriteSongs");

            migrationBuilder.RenameTable(
                name: "FavoriteSongs",
                newName: "Favorites");

            migrationBuilder.AddColumn<int>(
                name: "SongId",
                table: "Favorites",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Favorites",
                table: "Favorites",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_SongId",
                table: "Favorites",
                column: "SongId");

            migrationBuilder.AddForeignKey(
                name: "FK_Favorites_AddSong_SongId",
                table: "Favorites",
                column: "SongId",
                principalTable: "AddSong",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
