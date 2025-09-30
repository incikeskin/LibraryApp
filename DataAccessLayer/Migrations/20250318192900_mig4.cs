using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class mig4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookLoans_Writers_WriterID",
                table: "BookLoans");

            migrationBuilder.DropForeignKey(
                name: "FK_BookReviews_Writers_WriterID",
                table: "BookReviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Writers",
                table: "Writers");

            migrationBuilder.RenameTable(
                name: "Writers",
                newName: "Writerses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Writerses",
                table: "Writerses",
                column: "WriterID");

            migrationBuilder.AddForeignKey(
                name: "FK_BookLoans_Writerses_WriterID",
                table: "BookLoans",
                column: "WriterID",
                principalTable: "Writerses",
                principalColumn: "WriterID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookReviews_Writerses_WriterID",
                table: "BookReviews",
                column: "WriterID",
                principalTable: "Writerses",
                principalColumn: "WriterID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookLoans_Writerses_WriterID",
                table: "BookLoans");

            migrationBuilder.DropForeignKey(
                name: "FK_BookReviews_Writerses_WriterID",
                table: "BookReviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Writerses",
                table: "Writerses");

            migrationBuilder.RenameTable(
                name: "Writerses",
                newName: "Writers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Writers",
                table: "Writers",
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
    }
}
