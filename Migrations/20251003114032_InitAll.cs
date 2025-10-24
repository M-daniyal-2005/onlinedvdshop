using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopDVD.Migrations
{
    /// <inheritdoc />
    public partial class InitAll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ForumPosts_ForumThreads_ForumThreadId",
                table: "ForumPosts");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumPosts_ForumThreads_ForumThreadId",
                table: "ForumPosts",
                column: "ForumThreadId",
                principalTable: "ForumThreads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ForumPosts_ForumThreads_ForumThreadId",
                table: "ForumPosts");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumPosts_ForumThreads_ForumThreadId",
                table: "ForumPosts",
                column: "ForumThreadId",
                principalTable: "ForumThreads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
