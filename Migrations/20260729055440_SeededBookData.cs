using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagementSystemAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeededBookData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CopiesAvailable", "ISBN", "Title" },
                values: new object[,]
                {
                    { 1, "Andrew Hunt, David Thomas", 4, "9780135957059", "The Pragmatic Programmer" },
                    { 2, "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", 5, "9780201633610", "Design Patterns" },
                    { 3, "Martin Fowler", 2, "9780134757599", "Refactoring" },
                    { 4, "Eric Evans", 3, "9780321125217", "Domain-Driven Design" },
                    { 5, "Eric Freeman, Elisabeth Robson", 6, "9781492078005", "Head First Design Patterns" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
