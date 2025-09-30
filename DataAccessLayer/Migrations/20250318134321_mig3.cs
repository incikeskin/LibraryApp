using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class mig3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<int>(
                name: "WriterID",
                table: "BookLoans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Writers",
                columns: table => new
                {
                    WriterID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Writers", x => x.WriterID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookReviews_WriterID",
                table: "BookReviews",
                column: "WriterID");

            migrationBuilder.CreateIndex(
                name: "IX_BookLoans_WriterID",
                table: "BookLoans",
                column: "WriterID");

            migrationBuilder.AddForeignKey(
                name: "FK_BookLoans_Writers_WriterID",
                table: "BookLoans",
                column: "WriterID",
                principalTable: "Writers",
                principalColumn: "WriterID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookReviews_Writers_WriterID",
                table: "BookReviews",
                column: "WriterID",
                principalTable: "Writers",
                principalColumn: "WriterID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookLoans_Writers_WriterID",
                table: "BookLoans");

            migrationBuilder.DropForeignKey(
                name: "FK_BookReviews_Writers_WriterID",
                table: "BookReviews");

            migrationBuilder.DropTable(
                name: "Writers");

            migrationBuilder.DropIndex(
                name: "IX_BookReviews_WriterID",
                table: "BookReviews");

            migrationBuilder.DropIndex(
                name: "IX_BookLoans_WriterID",
                table: "BookLoans");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "BookReviews");

            migrationBuilder.DropColumn(
                name: "WriterID",
                table: "BookReviews");

            migrationBuilder.DropColumn(
                name: "WriterID",
                table: "BookLoans");
        }
    }
}
