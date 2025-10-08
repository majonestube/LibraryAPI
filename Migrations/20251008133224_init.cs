using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.AuthorId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CategoryName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookId);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "AuthorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "AuthorId", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "Roald", "Dahl" },
                    { 2, "Agatha", "Christie" },
                    { 3, "Mindy", "Kaling" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Crime" },
                    { 2, "Humour" },
                    { 3, "Children's books" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "AuthorId", "CategoryId", "Description", "Title", "Year" },
                values: new object[,]
                {
                    { 1, 1, 3, "Chaos ensues when the whacky candy inventor Willy Wonka releases chocolate containing golden tickets to visit hos factory.", "Charlie and the Chocolate Factory", 1964 },
                    { 2, 1, 3, "Ten year old Sofie is kidnapped by the Big Friendly Giant.", "BFG", 1982 },
                    { 3, 1, 3, "Matilda is much smarter than her family and everyone around her. In addition, she has some special powers...", "Matilda", 1988 },
                    { 4, 1, 1, "Mary Maloney was waiting for her husband to come home from work. Now and again she would glance up at the clock, but without anxiety, merely to please herself.", "Lamb to the Slaughter", 1953 },
                    { 5, 2, 1, "When a murder is committed on a stranded train, the suspect list becomes very limited.", "Murder on the Orient Express", 1934 },
                    { 6, 2, 1, "Meet the extraordinary detective Hercule Poirot.", "The Mysterious Affair at Styles", 1920 },
                    { 7, 3, 2, "The book consists mainly of humorous observational essays based on Kaling's life.", "Why Not Me?", 2015 },
                    { 8, 3, 2, "Mindy invites readers on a tour of her life and her unscientific observations on romance, friendship, and Hollywood.", "Is Everyone Hanging Out Without Me? (And Other Concerns)", 2011 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
