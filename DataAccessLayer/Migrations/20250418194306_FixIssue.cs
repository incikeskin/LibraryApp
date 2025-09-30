using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class FixIssue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookReviews_Writerses_WriterID",
                table: "BookReviews");

            migrationBuilder.DropIndex(
                name: "IX_BookReviews_WriterID",
                table: "BookReviews");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "BookReviews");

            migrationBuilder.DropColumn(
                name: "WriterID",
                table: "BookReviews");

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    CommentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookReviewID = table.Column<int>(type: "int", nullable: false),
                    WriterID = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.CommentID);
                    table.ForeignKey(
                        name: "FK_Comments_BookReviews_BookReviewID",
                        column: x => x.BookReviewID,
                        principalTable: "BookReviews",
                        principalColumn: "BookReviewID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Writerses_WriterID",
                        column: x => x.WriterID,
                        principalTable: "Writerses",
                        principalColumn: "WriterID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_BookReviewID",
                table: "Comments",
                column: "BookReviewID");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_WriterID",
                table: "Comments",
                column: "WriterID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "BookReviews",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WriterID",
                table: "BookReviews",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BookReviews_WriterID",
                table: "BookReviews",
                column: "WriterID");

            migrationBuilder.AddForeignKey(
                name: "FK_BookReviews_Writerses_WriterID",
                table: "BookReviews",
                column: "WriterID",
                principalTable: "Writerses",
                principalColumn: "WriterID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
